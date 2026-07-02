using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.IO;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RizkPlatform.Data;
using RizkPlatform.Models;

namespace RizkPlatform.Controllers;

public class AuthController : Controller
{
    private readonly ApplicationDbContext _context;

    public AuthController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: /Auth/Login
    [HttpGet]
    public IActionResult Login()
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return RedirectUserBasedOnRole();
        }
        return View();
    }

    // POST: /Auth/Login
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var user = await _context.Users
            .FirstOrDefaultAsync(u => u.Phone == model.Phone && u.Password == model.Password);

        if (user == null)
        {
            ModelState.AddModelError(string.Empty, "Invalid phone number or password.");
            return View(model);
        }

        if (user.IsBanned)
        {
            ModelState.AddModelError(string.Empty, "Your account has been permanently suspended due to multiple strikes.");
            return View(model);
        }

        await SignInUserAsync(user);

        return RedirectUserBasedOnRole();
    }

    // GET: /Auth/RegisterCustomer
    [HttpGet]
    public IActionResult RegisterCustomer()
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return RedirectUserBasedOnRole();
        }
        return View(new RegisterCustomerViewModel
        {
            // Default location coordinates (Cairo, Egypt) for mockup convenience
            Latitude = 30.0444,
            Longitude = 31.2357
        });
    }

    // POST: /Auth/RegisterCustomer
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RegisterCustomer(RegisterCustomerViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        // Check unique phone constraint
        var phoneExists = await _context.Users.AnyAsync(u => u.Phone == model.Phone);
        if (phoneExists)
        {
            ModelState.AddModelError(nameof(model.Phone), "This phone number is already registered.");
            return View(model);
        }

        // Create new User
        var user = new User
        {
            FullName = model.FullName,
            Phone = model.Phone,
            Password = model.Password,
            Role = UserRole.Customer,
            Location = model.Location,
            Latitude = model.Latitude,
            Longitude = model.Longitude,
            IsVerified = true,
            CreatedAt = DateTime.UtcNow
        };

        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        // Initialize Wallet with a starting balance for demo purposes
        var wallet = new Wallet
        {
            UserId = user.Id,
            AvailableBalance = 250.00m, // starting demo balance
            FrozenBalance = 0.00m
        };

        _context.Wallets.Add(wallet);
        await _context.SaveChangesAsync();

        // Sign in user
        await SignInUserAsync(user);

        return RedirectToAction("Index", "Customer");
    }

    // GET: /Auth/RegisterProvider
    [HttpGet]
    public async Task<IActionResult> RegisterProvider()
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return RedirectUserBasedOnRole();
        }

        ViewBag.Categories = await _context.Categories.ToListAsync();
        return View(new RegisterProviderViewModel
        {
            Latitude = 30.0444,
            Longitude = 31.2357
        });
    }

    // POST: /Auth/RegisterProvider
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RegisterProvider(RegisterProviderViewModel model)
    {
        // Re-populate categories in case we return with errors
        ViewBag.Categories = await _context.Categories.ToListAsync();

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        // Check unique phone constraint
        var phoneExists = await _context.Users.AnyAsync(u => u.Phone == model.Phone);
        if (phoneExists)
        {
            ModelState.AddModelError(nameof(model.Phone), "This phone number is already registered.");
            return View(model);
        }

        // Validate Category exists
        var categoryExists = await _context.Categories.AnyAsync(c => c.Id == model.CategoryId);
        if (!categoryExists)
        {
            ModelState.AddModelError(nameof(model.CategoryId), "Please select a valid service category.");
            return View(model);
        }

        // Create user
        var user = new User
        {
            FullName = model.FullName,
            Phone = model.Phone,
            Password = model.Password,
            Role = UserRole.Provider,
            Location = model.Location,
            Latitude = model.Latitude,
            Longitude = model.Longitude,
            IsVerified = false, // Providers require admin audit
            CreatedAt = DateTime.UtcNow
        };

        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        // Create provider profile with physical file uploads
        string criminalRecordPath = "";
        string nationalIdPath = "";
        var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", "providers");
        if (!Directory.Exists(uploadsFolder))
        {
            Directory.CreateDirectory(uploadsFolder);
        }

        if (model.CriminalRecord != null && model.CriminalRecord.Length > 0)
        {
            var uniqueFileName = Guid.NewGuid().ToString() + "_" + Path.GetFileName(model.CriminalRecord.FileName);
            var filePath = Path.Combine(uploadsFolder, uniqueFileName);
            using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                await model.CriminalRecord.CopyToAsync(fileStream);
            }
            criminalRecordPath = "/uploads/providers/" + uniqueFileName;
        }

        if (model.NationalIdCardImage != null && model.NationalIdCardImage.Length > 0)
        {
            var uniqueFileName = Guid.NewGuid().ToString() + "_" + Path.GetFileName(model.NationalIdCardImage.FileName);
            var filePath = Path.Combine(uploadsFolder, uniqueFileName);
            using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                await model.NationalIdCardImage.CopyToAsync(fileStream);
            }
            nationalIdPath = "/uploads/providers/" + uniqueFileName;
        }

        var profile = new ProviderProfile
        {
            UserId = user.Id,
            Bio = model.Bio,
            CriminalRecord = criminalRecordPath,
            NationalIdCardImage = nationalIdPath,
            YearsOfExperience = model.YearsOfExperience,
            CategoryId = model.CategoryId
        };

        _context.ProviderProfiles.Add(profile);

        // Initialize Wallet for Provider
        var wallet = new Wallet
        {
            UserId = user.Id,
            AvailableBalance = 0.00m,
            FrozenBalance = 0.00m
        };

        _context.Wallets.Add(wallet);
        await _context.SaveChangesAsync();

        // Sign in user
        await SignInUserAsync(user);

        // Redirect to Home index with message
        TempData["SuccessMessage"] = "Provider registration successful! Your profile is pending verification by an administrator.";
        return RedirectToAction("Index", "Home");
    }

    // POST or GET: /Auth/Logout
    [HttpPost]
    [HttpGet]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction("Index", "Home");
    }

    private async Task SignInUserAsync(User user)
    {
        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.FullName),
            new Claim(ClaimTypes.Role, user.Role.ToString()),
            new Claim(ClaimTypes.MobilePhone, user.Phone)
        };

        var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        var authProperties = new AuthenticationProperties
        {
            IsPersistent = true,
            ExpiresUtc = DateTimeOffset.UtcNow.AddMinutes(60)
        };

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(claimsIdentity),
            authProperties);
    }

    private IActionResult RedirectUserBasedOnRole()
    {
        if (User.IsInRole("Customer"))
        {
            return RedirectToAction("Index", "Customer");
        }
        if (User.IsInRole("Provider"))
        {
            return RedirectToAction("Index", "Provider");
        }
        return RedirectToAction("Index", "Home");
    }
}

#region ViewModels

public class LoginViewModel
{
    [Required(ErrorMessage = "Phone number is required.")]
    [Phone(ErrorMessage = "Invalid phone format.")]
    [StringLength(20)]
    public string Phone { get; set; } = string.Empty;

    [Required(ErrorMessage = "Password is required.")]
    [DataType(DataType.Password)]
    [StringLength(100)]
    public string Password { get; set; } = string.Empty;
}

public class RegisterCustomerViewModel
{
    [Required(ErrorMessage = "Full Name is required.")]
    [StringLength(100, ErrorMessage = "Full name cannot exceed 100 characters.")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Phone number is required.")]
    [Phone(ErrorMessage = "Invalid phone number.")]
    [StringLength(20, ErrorMessage = "Phone cannot exceed 20 characters.")]
    public string Phone { get; set; } = string.Empty;

    [Required(ErrorMessage = "Password is required.")]
    [DataType(DataType.Password)]
    [StringLength(100, MinimumLength = 6, ErrorMessage = "Password must be between 6 and 100 characters.")]
    public string Password { get; set; } = string.Empty;

    [Required(ErrorMessage = "Location address is required.")]
    [StringLength(255, ErrorMessage = "Location address cannot exceed 255 characters.")]
    public string Location { get; set; } = string.Empty;

    [Required]
    [Range(-90, 90, ErrorMessage = "Invalid latitude value.")]
    public double Latitude { get; set; }

    [Required]
    [Range(-180, 180, ErrorMessage = "Invalid longitude value.")]
    public double Longitude { get; set; }
}

public class RegisterProviderViewModel
{
    [Required(ErrorMessage = "Full Name is required.")]
    [StringLength(100, ErrorMessage = "Full name cannot exceed 100 characters.")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Phone number is required.")]
    [Phone(ErrorMessage = "Invalid phone number.")]
    [StringLength(20, ErrorMessage = "Phone cannot exceed 20 characters.")]
    public string Phone { get; set; } = string.Empty;

    [Required(ErrorMessage = "Password is required.")]
    [DataType(DataType.Password)]
    [StringLength(100, MinimumLength = 6, ErrorMessage = "Password must be between 6 and 100 characters.")]
    public string Password { get; set; } = string.Empty;

    [Required(ErrorMessage = "Location address is required.")]
    [StringLength(255, ErrorMessage = "Location address cannot exceed 255 characters.")]
    public string Location { get; set; } = string.Empty;

    [Required]
    [Range(-90, 90, ErrorMessage = "Invalid latitude value.")]
    public double Latitude { get; set; }

    [Required]
    [Range(-180, 180, ErrorMessage = "Invalid longitude value.")]
    public double Longitude { get; set; }

    [Required(ErrorMessage = "Bio description is required.")]
    [StringLength(1000, ErrorMessage = "Bio cannot exceed 1000 characters.")]
    public string Bio { get; set; } = string.Empty;

    [Required(ErrorMessage = "Criminal record document file is required.")]
    public IFormFile CriminalRecord { get; set; } = null!;

    [Required(ErrorMessage = "National ID Card Image file is required.")]
    public IFormFile NationalIdCardImage { get; set; } = null!;

    [Required(ErrorMessage = "Years of experience is required.")]
    [Range(0, 100, ErrorMessage = "Years of experience must be between 0 and 100.")]
    public int YearsOfExperience { get; set; }

    [Required(ErrorMessage = "Please select a Category.")]
    [Display(Name = "Service Category")]
    public int CategoryId { get; set; }
}

#endregion
