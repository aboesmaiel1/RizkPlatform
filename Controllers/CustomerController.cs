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

[Authorize(Roles = "Customer")]
public class CustomerController : Controller
{
    private readonly ApplicationDbContext _context;

    public CustomerController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: /Customer/Index
    public async Task<IActionResult> Index()
    {
        var userIdString = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userIdString) || !int.TryParse(userIdString, out int customerId))
        {
            return Challenge(); // Prompts login
        }

        var customer = await _context.Users
            .Include(u => u.Wallet)
            .Include(u => u.ServiceRequests)
                .ThenInclude(sr => sr.Category)
            .Include(u => u.ServiceRequests)
                .ThenInclude(sr => sr.Proposals)
                    .ThenInclude(p => p.Provider)
            .Include(u => u.ServiceRequests)
                .ThenInclude(sr => sr.Visits)
            .FirstOrDefaultAsync(u => u.Id == customerId);

        if (customer == null)
        {
            return NotFound("Customer not found.");
        }

        // Apply Strike visibility penalty in memory
        foreach (var req in customer.ServiceRequests)
        {
            req.Proposals = req.Proposals
                .OrderByDescending(p => 1.0 - (p.Provider.StrikesCount * 0.1))
                .ToList();
        }

        // Auto-initialize Wallet if somehow missing
        if (customer.Wallet == null)
        {
            customer.Wallet = new Wallet
            {
                UserId = customerId,
                AvailableBalance = 0.00m,
                FrozenBalance = 0.00m
            };
            _context.Wallets.Add(customer.Wallet);
            await _context.SaveChangesAsync();
        }

        // Get categories to populate the "Create Request" form dropdown
        ViewBag.Categories = await _context.Categories.ToListAsync();

        return View(customer);
    }

    // POST: /Customer/AddMockFunds
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddMockFunds()
    {
        var userIdString = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userIdString) || !int.TryParse(userIdString, out int customerId))
        {
            return Challenge();
        }

        var wallet = await _context.Wallets.FirstOrDefaultAsync(w => w.UserId == customerId);
        if (wallet == null)
        {
            wallet = new Wallet
            {
                UserId = customerId,
                AvailableBalance = 0.00m,
                FrozenBalance = 0.00m
            };
            _context.Wallets.Add(wallet);
        }

        wallet.AvailableBalance += 100.00m;

        // Log transaction
        var log = new TransactionLog
        {
            WalletId = wallet.Id,
            Amount = 100.00m,
            Type = "Recharge",
            CreatedAt = DateTime.UtcNow
        };
        _context.TransactionLogs.Add(log);

        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = "$100.00 added to your available balance successfully!";
        return RedirectToAction(nameof(Index));
    }

    // POST: /Customer/CreateMockRequest
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateMockRequest(string title, string description, int categoryId, string location)
    {
        var userIdString = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userIdString) || !int.TryParse(userIdString, out int customerId))
        {
            return Challenge();
        }

        if (string.IsNullOrWhiteSpace(title) || string.IsNullOrWhiteSpace(description) || string.IsNullOrWhiteSpace(location))
        {
            TempData["ErrorMessage"] = "Please fill in all service request fields.";
            return RedirectToAction(nameof(Index));
        }

        var categoryExists = await _context.Categories.AnyAsync(c => c.Id == categoryId);
        if (!categoryExists)
        {
            TempData["ErrorMessage"] = "Invalid category selected.";
            return RedirectToAction(nameof(Index));
        }

        var serviceRequest = new ServiceRequest
        {
            Title = title,
            Description = description,
            CategoryId = categoryId,
            Location = location,
            CustomerId = customerId,
            Status = ServiceRequestStatus.Open_For_Bidding,
            Latitude = 30.0444, // Default mock values
            Longitude = 31.2357
        };

        _context.ServiceRequests.Add(serviceRequest);
        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = $"Service Request '{title}' created successfully and is now open for bidding!";
        return RedirectToAction(nameof(Index));
    }

    // POST: /Customer/AcceptProposal
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AcceptProposal(int proposalId)
    {
        var userIdString = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userIdString) || !int.TryParse(userIdString, out int customerId))
        {
            return Challenge();
        }

        var proposal = await _context.Proposals
            .Include(p => p.Provider)
            .Include(p => p.ServiceRequest)
            .FirstOrDefaultAsync(p => p.Id == proposalId && p.ServiceRequest.CustomerId == customerId);

        if (proposal == null)
        {
            TempData["ErrorMessage"] = "Proposal not found or unauthorized.";
            return RedirectToAction(nameof(Index));
        }

        if (proposal.ServiceRequest.Status != ServiceRequestStatus.Open_For_Bidding)
        {
            TempData["ErrorMessage"] = "This request is no longer open for bidding.";
            return RedirectToAction(nameof(Index));
        }

        // Accept the selected proposal
        proposal.Status = ProposalStatus.Accepted;

        // Reject other proposals for this service request
        var otherProposals = await _context.Proposals
            .Where(p => p.ServiceRequestId == proposal.ServiceRequestId && p.Id != proposalId)
            .ToListAsync();
        foreach (var other in otherProposals)
        {
            other.Status = ProposalStatus.Rejected;
        }

        // Set the service request to assigned
        proposal.ServiceRequest.Status = ServiceRequestStatus.Provider_Assigned;

        // Create the associated Visit record
        var visit = new Visit
        {
            ServiceRequestId = proposal.ServiceRequestId,
            ProposalId = proposal.Id,
            Status = VisitStatus.Pending
        };
        _context.Visits.Add(visit);

        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = $"Proposal from {proposal.Provider.FullName} accepted! The provider has been assigned to this request.";
        return RedirectToAction(nameof(Index));
    }

    // POST: /Customer/AcceptFinalQuote
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AcceptFinalQuote(int visitId)
    {
        var userIdString = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userIdString) || !int.TryParse(userIdString, out int customerId))
        {
            return Challenge();
        }

        var visit = await _context.Visits
            .Include(v => v.Proposal)
                .ThenInclude(p => p.Provider)
            .Include(v => v.ServiceRequest)
            .FirstOrDefaultAsync(v => v.Id == visitId && v.ServiceRequest.CustomerId == customerId);

        if (visit == null)
        {
            TempData["ErrorMessage"] = "Job not found or unauthorized.";
            return RedirectToAction(nameof(Index));
        }

        if (visit.Status != VisitStatus.Arrived || !visit.FinalQuote.HasValue)
        {
            TempData["ErrorMessage"] = "A final repair quote has not been submitted or is not ready for acceptance.";
            return RedirectToAction(nameof(Index));
        }

        var finalQuoteValue = visit.FinalQuote.Value;
        var visitFee = visit.Proposal.VisitFee;
        var totalCost = visitFee + finalQuoteValue;

        // Fetch customer's wallet
        var customerWallet = await _context.Wallets.FirstOrDefaultAsync(w => w.UserId == customerId);
        if (customerWallet == null || customerWallet.AvailableBalance < totalCost)
        {
            TempData["ErrorMessage"] = $"Insufficient wallet balance. You need ${totalCost:N2} but have only ${(customerWallet?.AvailableBalance ?? 0.00m):N2}. Please add funds.";
            return RedirectToAction(nameof(Index));
        }

        // Deduct from customer wallet
        customerWallet.AvailableBalance -= totalCost;

        // Log customer payment transaction
        var customerTxn = new TransactionLog
        {
            WalletId = customerWallet.Id,
            Amount = -totalCost,
            Type = "Transfer",
            CreatedAt = DateTime.UtcNow
        };
        _context.TransactionLogs.Add(customerTxn);

        // Fetch provider's wallet
        var providerId = visit.Proposal.ProviderId;
        var providerWallet = await _context.Wallets.FirstOrDefaultAsync(w => w.UserId == providerId);
        if (providerWallet == null)
        {
            providerWallet = new Wallet
            {
                UserId = providerId,
                AvailableBalance = 0.00m,
                FrozenBalance = 0.00m
            };
            _context.Wallets.Add(providerWallet);
            await _context.SaveChangesAsync();
        }

        // Deduct 15% platform commission from finalRepairCost, credit remaining 85% + 100% of visitFee to provider's wallet
        var commission = finalQuoteValue * 0.15m;
        var providerEarnings = visitFee + (finalQuoteValue * 0.85m);

        providerWallet.AvailableBalance += providerEarnings;

        // Log provider earnings transaction
        var providerTxn = new TransactionLog
        {
            WalletId = providerWallet.Id,
            Amount = providerEarnings,
            Type = "Transfer",
            CreatedAt = DateTime.UtcNow
        };
        _context.TransactionLogs.Add(providerTxn);

        // Update status values
        visit.Status = VisitStatus.Completed;
        visit.ServiceRequest.Status = ServiceRequestStatus.Completed;

        // Log system audit event for commission
        var audit = new AuditLog
        {
            AdminId = 1, // System admin ID
            Action = $"Processed payment for visit #{visit.Id}. Paid total: ${totalCost:N2} (Repair: ${finalQuoteValue:N2}, Travel: ${visitFee:N2}). Commission (15%): ${commission:N2} retained. Provider earnings: ${providerEarnings:N2}.",
            TargetUserId = providerId,
            CreatedAt = DateTime.UtcNow
        };
        _context.AuditLogs.Add(audit);

        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = $"Repair quote accepted! Paid total of ${totalCost:N2} to provider (Visit Fee: ${visitFee:N2}, Repair: ${(finalQuoteValue * 0.85m):N2} after 15% platform fee). Job completed!";
        return RedirectToAction(nameof(Index));
    }

    // POST: /Customer/CancelVisit
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CancelVisit(int visitId)
    {
        var userIdString = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userIdString) || !int.TryParse(userIdString, out int customerId))
        {
            return Challenge();
        }

        var visit = await _context.Visits
            .Include(v => v.Proposal)
            .Include(v => v.ServiceRequest)
            .FirstOrDefaultAsync(v => v.Id == visitId && v.ServiceRequest.CustomerId == customerId);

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

        // Cancel the visit, set request back to Open_For_Bidding, and reject proposal
        visit.Status = VisitStatus.Cancelled;
        visit.ServiceRequest.Status = ServiceRequestStatus.Open_For_Bidding;
        visit.Proposal.Status = ProposalStatus.Rejected;

        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = "Visit cancelled successfully. The request has been reopened for bids.";
        return RedirectToAction(nameof(Index));
    }
}
