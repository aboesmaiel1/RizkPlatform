using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RizkPlatform.Data;
using RizkPlatform.Models;

namespace RizkPlatform.Controllers;

[Authorize(Roles = "Provider")]
public class ProviderController : Controller
{
    private readonly ApplicationDbContext _context;

    public ProviderController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: /Provider/Index
    public async Task<IActionResult> Index()
    {
        var userIdString = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userIdString) || !int.TryParse(userIdString, out int providerId))
        {
            return Challenge();
        }

        var provider = await _context.Users
            .Include(u => u.Wallet)
            .Include(u => u.ProviderProfile)
                .ThenInclude(pp => pp!.Category)
            .FirstOrDefaultAsync(u => u.Id == providerId);

        if (provider == null)
        {
            return NotFound("Provider not found.");
        }

        // Auto-initialize Wallet if missing
        if (provider.Wallet == null)
        {
            provider.Wallet = new Wallet
            {
                UserId = providerId,
                AvailableBalance = 0.00m,
                FrozenBalance = 0.00m
            };
            _context.Wallets.Add(provider.Wallet);
            await _context.SaveChangesAsync();
        }

        int categoryId = provider.ProviderProfile?.CategoryId ?? 0;

        // 1. Available service requests in provider's category that don't have a proposal from this provider yet
        ViewBag.AvailableRequests = await _context.ServiceRequests
            .Include(sr => sr.Customer)
            .Include(sr => sr.Category)
            .Where(sr => sr.Status == ServiceRequestStatus.Open_For_Bidding &&
                         sr.CategoryId == categoryId &&
                         !sr.Proposals.Any(p => p.ProviderId == providerId))
            .ToListAsync();

        // 2. Pending proposals submitted by this provider
        ViewBag.PendingProposals = await _context.Proposals
            .Include(p => p.ServiceRequest)
                .ThenInclude(sr => sr.Category)
            .Where(p => p.ProviderId == providerId && p.Status == ProposalStatus.Pending)
            .ToListAsync();

        // 3. Active assigned jobs (visits that are not Completed or Cancelled)
        ViewBag.ActiveJobs = await _context.Visits
            .Include(v => v.ServiceRequest)
                .ThenInclude(sr => sr.Customer)
            .Include(v => v.ServiceRequest)
                .ThenInclude(sr => sr.Category)
            .Include(v => v.Proposal)
            .Where(v => v.Proposal.ProviderId == providerId &&
                         v.Status != VisitStatus.Completed &&
                         v.Status != VisitStatus.Cancelled)
            .ToListAsync();

        // 4. Offline wallet recharge requests submitted by this provider
        ViewBag.RechargeRequests = await _context.RechargeRequests
            .Where(r => r.WalletId == provider.Wallet.Id)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync();

        return View(provider);
    }

    // POST: /Provider/SubmitBid
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SubmitBid(int serviceRequestId, decimal visitFee)
    {
        var userIdString = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userIdString) || !int.TryParse(userIdString, out int providerId))
        {
            return Challenge();
        }

        if (visitFee <= 0)
        {
            TempData["ErrorMessage"] = "Visit fee must be greater than $0.00.";
            return RedirectToAction(nameof(Index));
        }

        // Verify request exists and is open for bidding
        var request = await _context.ServiceRequests
            .Include(sr => sr.Proposals)
            .FirstOrDefaultAsync(sr => sr.Id == serviceRequestId);

        if (request == null)
        {
            TempData["ErrorMessage"] = "Service request not found.";
            return RedirectToAction(nameof(Index));
        }

        if (request.Status != ServiceRequestStatus.Open_For_Bidding)
        {
            TempData["ErrorMessage"] = "This request is no longer open for bidding.";
            return RedirectToAction(nameof(Index));
        }

        // Verify provider hasn't already bid
        if (request.Proposals.Any(p => p.ProviderId == providerId))
        {
            TempData["ErrorMessage"] = "You have already submitted a proposal for this request.";
            return RedirectToAction(nameof(Index));
        }

        var proposal = new Proposal
        {
            ServiceRequestId = serviceRequestId,
            ProviderId = providerId,
            VisitFee = visitFee,
            Status = ProposalStatus.Pending
        };

        _context.Proposals.Add(proposal);
        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = $"Your bid of ${visitFee:N2} has been submitted successfully!";
        return RedirectToAction(nameof(Index));
    }

    // POST: /Provider/UpdateVisitStatus
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateVisitStatus(int visitId, VisitStatus status)
    {
        var userIdString = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userIdString) || !int.TryParse(userIdString, out int providerId))
        {
            return Challenge();
        }

        if (status != VisitStatus.On_The_Way && status != VisitStatus.Arrived)
        {
            TempData["ErrorMessage"] = "Invalid status transition. Complete and Cancel actions must follow their respective flows.";
            return RedirectToAction(nameof(Index));
        }

        var visit = await _context.Visits
            .Include(v => v.Proposal)
            .Include(v => v.ServiceRequest)
            .FirstOrDefaultAsync(v => v.Id == visitId && v.Proposal.ProviderId == providerId);

        if (visit == null)
        {
            TempData["ErrorMessage"] = "Assigned job not found or unauthorized.";
            return RedirectToAction(nameof(Index));
        }

        // Update status of visit
        visit.Status = status;

        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = $"Job status updated to '{status.ToString().Replace('_', ' ')}' successfully!";
        return RedirectToAction(nameof(Index));
    }

    // POST: /Provider/CancelVisit
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CancelVisit(int visitId)
    {
        var userIdString = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userIdString) || !int.TryParse(userIdString, out int providerId))
        {
            return Challenge();
        }

        var visit = await _context.Visits
            .Include(v => v.Proposal)
            .Include(v => v.ServiceRequest)
            .FirstOrDefaultAsync(v => v.Id == visitId && v.Proposal.ProviderId == providerId);

        if (visit == null)
        {
            TempData["ErrorMessage"] = "Job not found or unauthorized.";
            return RedirectToAction(nameof(Index));
        }

        // Grace Period Validation: cannot cancel if 30 minutes have passed since FinalQuote was submitted
        if (visit.FinalQuoteSubmittedAt.HasValue)
        {
            var timePassed = DateTime.UtcNow - visit.FinalQuoteSubmittedAt.Value;
            if (timePassed.TotalMinutes > 30)
            {
                TempData["ErrorMessage"] = "Generic Error: Users cannot cancel the visit if 30 minutes have passed since the Final Quote was submitted.";
                return RedirectToAction(nameof(Index));
            }
        }

        // Revert status of service request back to Open_For_Bidding and mark visit Cancelled
        visit.Status = VisitStatus.Cancelled;
        visit.ServiceRequest.Status = ServiceRequestStatus.Open_For_Bidding;
        visit.Proposal.Status = ProposalStatus.Rejected;

        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = "You have successfully cancelled this job assignment. The request is open for bidding again.";
        return RedirectToAction(nameof(Index));
    }

    // POST: /Provider/SubmitFinalQuote
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SubmitFinalQuote(int visitId, decimal finalRepairCost)
    {
        var userIdString = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userIdString) || !int.TryParse(userIdString, out int providerId))
        {
            return Challenge();
        }

        if (finalRepairCost <= 0)
        {
            TempData["ErrorMessage"] = "Final repair quote must be greater than $0.00.";
            return RedirectToAction(nameof(Index));
        }

        var visit = await _context.Visits
            .Include(v => v.Proposal)
                .ThenInclude(p => p.Provider)
            .Include(v => v.ServiceRequest)
            .FirstOrDefaultAsync(v => v.Id == visitId && v.Proposal.ProviderId == providerId);

        if (visit == null)
        {
            TempData["ErrorMessage"] = "Assigned job not found or unauthorized.";
            return RedirectToAction(nameof(Index));
        }

        // Set final quote details
        visit.FinalQuote = finalRepairCost;
        visit.FinalQuoteSubmittedAt = DateTime.UtcNow;
        visit.Status = VisitStatus.Arrived; // Maintain arrived state with quote details filled

        // Create notification for customer
        var notification = new Notification
        {
            UserId = visit.ServiceRequest.CustomerId,
            Message = $"Provider {visit.Proposal.Provider.FullName} has submitted a final repair quote of ${finalRepairCost:N2}",
            IsRead = false,
            CreatedAt = DateTime.UtcNow
        };
        _context.Notifications.Add(notification);

        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = $"Final repair quote of ${finalRepairCost:N2} submitted successfully for client review!";
        return RedirectToAction(nameof(Index));
    }

    // POST: /Provider/SubmitRecharge
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SubmitRecharge(decimal amount, string referenceNumber)
    {
        var userIdString = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userIdString) || !int.TryParse(userIdString, out int providerId))
        {
            return Challenge();
        }

        if (amount <= 0)
        {
            TempData["ErrorMessage"] = "Recharge amount must be greater than $0.00.";
            return RedirectToAction(nameof(Index));
        }

        if (string.IsNullOrWhiteSpace(referenceNumber))
        {
            TempData["ErrorMessage"] = "Please provide a valid reference number.";
            return RedirectToAction(nameof(Index));
        }

        var wallet = await _context.Wallets.FirstOrDefaultAsync(w => w.UserId == providerId);
        if (wallet == null)
        {
            wallet = new Wallet
            {
                UserId = providerId,
                AvailableBalance = 0.00m,
                FrozenBalance = 0.00m
            };
            _context.Wallets.Add(wallet);
            await _context.SaveChangesAsync();
        }

        var request = new RechargeRequest
        {
            WalletId = wallet.Id,
            Amount = amount,
            ReferenceNumber = referenceNumber,
            Status = RechargeRequestStatus.Pending,
            CreatedAt = DateTime.UtcNow
        };

        _context.RechargeRequests.Add(request);
        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = $"Offline recharge request for ${amount:N2} submitted successfully! Status is pending administrator approval.";
        return RedirectToAction(nameof(Index));
    }
}
