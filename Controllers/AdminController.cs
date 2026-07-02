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

[Authorize(Roles = "Admin")]
public class AdminController : Controller
{
    private readonly ApplicationDbContext _context;

    public AdminController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: /Admin/Index
    public async Task<IActionResult> Index()
    {
        // 1. Fetch pending unverified providers
        ViewBag.PendingProviders = await _context.Users
            .Include(u => u.ProviderProfile)
                .ThenInclude(pp => pp!.Category)
            .Where(u => u.Role == UserRole.Provider && !u.IsVerified)
            .ToListAsync();

        // 2. Fetch pending recharge requests
        ViewBag.PendingRecharges = await _context.RechargeRequests
            .Include(r => r.Wallet)
                .ThenInclude(w => w.User)
            .Where(r => r.Status == RechargeRequestStatus.Pending)
            .ToListAsync();

        // 3. Fetch recent transaction logs (last 30)
        ViewBag.TransactionLogs = await _context.TransactionLogs
            .Include(t => t.Wallet)
                .ThenInclude(w => w.User)
            .OrderByDescending(t => t.CreatedAt)
            .Take(30)
            .ToListAsync();

        // 4. Fetch recent system audit logs (last 30)
        ViewBag.AuditLogs = await _context.AuditLogs
            .Include(a => a.Admin)
            .Include(a => a.TargetUser)
            .OrderByDescending(a => a.CreatedAt)
            .Take(30)
            .ToListAsync();

        // 5. Gather simple dashboard stats
        ViewBag.TotalCustomers = await _context.Users.CountAsync(u => u.Role == UserRole.Customer);
        ViewBag.TotalProviders = await _context.Users.CountAsync(u => u.Role == UserRole.Provider);
        ViewBag.VerifiedProviders = await _context.Users.CountAsync(u => u.Role == UserRole.Provider && u.IsVerified);
        ViewBag.TotalCompletedJobs = await _context.ServiceRequests.CountAsync(s => s.Status == ServiceRequestStatus.Completed);

        // 6. Fetch all verified providers
        ViewBag.ActiveProviders = await _context.Users
            .Include(u => u.ProviderProfile)
                .ThenInclude(pp => pp!.Category)
            .Where(u => u.Role == UserRole.Provider && u.IsVerified)
            .ToListAsync();

        return View();
    }

    // POST: /Admin/VerifyProvider
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> VerifyProvider(int providerId, bool approve)
    {
        var adminIdString = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(adminIdString) || !int.TryParse(adminIdString, out int adminId))
        {
            return Challenge();
        }

        var provider = await _context.Users
            .Include(u => u.ProviderProfile)
            .FirstOrDefaultAsync(u => u.Id == providerId && u.Role == UserRole.Provider);

        if (provider == null)
        {
            TempData["ErrorMessage"] = "Provider not found.";
            return RedirectToAction(nameof(Index));
        }

        if (approve)
        {
            provider.IsVerified = true;

            var log = new AuditLog
            {
                AdminId = adminId,
                Action = $"Approved Provider verification for: {provider.FullName} (Phone: {provider.Phone}).",
                TargetUserId = provider.Id,
                CreatedAt = DateTime.UtcNow
            };
            _context.AuditLogs.Add(log);

            TempData["SuccessMessage"] = $"Provider '{provider.FullName}' has been approved and verified successfully.";
        }
        else
        {
            // Reject: Remove user and profile from database to maintain hygiene
            var providerName = provider.FullName;
            var providerPhone = provider.Phone;
            
            _context.Users.Remove(provider);

            var log = new AuditLog
            {
                AdminId = adminId,
                Action = $"Rejected Provider application for: {providerName} (Phone: {providerPhone}). Application removed from system.",
                CreatedAt = DateTime.UtcNow
            };
            _context.AuditLogs.Add(log);

            TempData["SuccessMessage"] = $"Provider application for '{providerName}' was rejected and removed.";
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    // POST: /Admin/ApproveRecharge
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ApproveRecharge(int requestId, bool approve)
    {
        var adminIdString = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(adminIdString) || !int.TryParse(adminIdString, out int adminId))
        {
            return Challenge();
        }

        var request = await _context.RechargeRequests
            .Include(r => r.Wallet)
                .ThenInclude(w => w.User)
            .FirstOrDefaultAsync(r => r.Id == requestId);

        if (request == null)
        {
            TempData["ErrorMessage"] = "Recharge request not found.";
            return RedirectToAction(nameof(Index));
        }

        if (request.Status != RechargeRequestStatus.Pending)
        {
            TempData["ErrorMessage"] = "This recharge request has already been processed.";
            return RedirectToAction(nameof(Index));
        }

        var providerName = request.Wallet.User?.FullName ?? "Unknown Provider";

        if (approve)
        {
            request.Status = RechargeRequestStatus.Approved;
            
            // Credit wallet balance
            request.Wallet.AvailableBalance += request.Amount;

            // Log deposit transaction in TransactionLogs
            var txn = new TransactionLog
            {
                WalletId = request.WalletId,
                Amount = request.Amount,
                Type = "Recharge",
                CreatedAt = DateTime.UtcNow
            };
            _context.TransactionLogs.Add(txn);

            // Log admin audit event
            var log = new AuditLog
            {
                AdminId = adminId,
                Action = $"Approved offline wallet recharge of ${request.Amount:N2} for provider: {providerName} (Ref: {request.ReferenceNumber}).",
                TargetUserId = request.Wallet.UserId,
                CreatedAt = DateTime.UtcNow
            };
            _context.AuditLogs.Add(log);

            TempData["SuccessMessage"] = $"Recharge request of ${request.Amount:N2} for '{providerName}' has been approved and credited.";
        }
        else
        {
            request.Status = RechargeRequestStatus.Rejected;

            // Log rejection audit event
            var log = new AuditLog
            {
                AdminId = adminId,
                Action = $"Rejected offline wallet recharge of ${request.Amount:N2} for provider: {providerName} (Ref: {request.ReferenceNumber}).",
                TargetUserId = request.Wallet.UserId,
                CreatedAt = DateTime.UtcNow
            };
            _context.AuditLogs.Add(log);

            TempData["SuccessMessage"] = $"Recharge request of ${request.Amount:N2} for '{providerName}' has been rejected.";
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    // POST: /Admin/IssueStrike
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> IssueStrike(int providerId, string reason)
    {
        var adminIdString = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(adminIdString) || !int.TryParse(adminIdString, out int adminId))
        {
            return Challenge();
        }

        if (string.IsNullOrWhiteSpace(reason))
        {
            TempData["ErrorMessage"] = "Please provide a reason for the strike.";
            return RedirectToAction(nameof(Index));
        }

        var provider = await _context.Users
            .FirstOrDefaultAsync(u => u.Id == providerId && u.Role == UserRole.Provider);

        if (provider == null)
        {
            TempData["ErrorMessage"] = "Provider not found.";
            return RedirectToAction(nameof(Index));
        }

        // Create a new Strike
        var strike = new Strike
        {
            ProviderId = providerId,
            Reason = reason,
            CreatedAt = DateTime.UtcNow
        };
        _context.Strikes.Add(strike);

        // Increment strike count
        provider.StrikesCount += 1;

        // Log admin audit event
        var log = new AuditLog
        {
            AdminId = adminId,
            Action = $"Issued strike to provider: {provider.FullName} (Reason: {reason}). Strikes count: {provider.StrikesCount}/3.",
            TargetUserId = providerId,
            CreatedAt = DateTime.UtcNow
        };
        _context.AuditLogs.Add(log);

        await _context.SaveChangesAsync();

        if (provider.IsBanned)
        {
            TempData["SuccessMessage"] = $"Strike issued successfully. Provider '{provider.FullName}' has reached 3 strikes and has been permanently suspended.";
        }
        else
        {
            TempData["SuccessMessage"] = $"Strike issued successfully to provider '{provider.FullName}' (Strikes: {provider.StrikesCount}/3).";
        }

        return RedirectToAction(nameof(Index));
    }
}
