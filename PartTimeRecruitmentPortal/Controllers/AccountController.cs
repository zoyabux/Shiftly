using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using PartTimeRecruitmentPortal.Helpers;
using PartTimeRecruitmentPortal.Models;
using PartTimeRecruitmentPortal.Services;
using PartTimeRecruitmentPortal.ViewModels;

namespace PartTimeRecruitmentPortal.Controllers;

public class AccountController : Controller
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly ProfileService _profiles;
    private readonly ILogger<AccountController> _logger;

    public AccountController(
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager,
        ProfileService profiles,
        ILogger<AccountController> logger)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _profiles = profiles;
        _logger = logger;
    }

    [HttpGet]
    public IActionResult Login(string? returnUrl = null) =>
        View(new LoginViewModel { ReturnUrl = returnUrl });

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var user = await _userManager.FindByEmailAsync(model.Email);
        if (user is null || !user.IsActive)
        {
            ModelState.AddModelError(string.Empty, "Invalid login attempt.");
            return View(model);
        }

        var result = await _signInManager.PasswordSignInAsync(user, model.Password, model.RememberMe, lockoutOnFailure: true);
        if (!result.Succeeded)
        {
            ModelState.AddModelError(string.Empty, result.IsLockedOut ? "This account is locked. Try again later." : "Invalid login attempt.");
            return View(model);
        }

        _logger.LogInformation("User {UserId} signed in.", user.Id);
        if (!string.IsNullOrWhiteSpace(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl))
        {
            return Redirect(model.ReturnUrl);
        }

        return RedirectToDashboard(user);
    }

    [HttpGet]
    public IActionResult Register() => View(new RegisterViewModel());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        if (model.AccountType == AccountType.Employer && string.IsNullOrWhiteSpace(model.BusinessName))
        {
            ModelState.AddModelError(nameof(model.BusinessName), "Business name is required for employer accounts.");
        }

        if (model.AccountType == AccountType.Admin)
        {
            ModelState.AddModelError(nameof(model.AccountType), "Administrator accounts cannot be self-registered.");
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var user = new ApplicationUser
        {
            UserName = model.Email.Trim(),
            Email = model.Email.Trim(),
            FullName = model.FullName.Trim(),
            PhoneNumber = model.Phone,
            AccountType = model.AccountType,
            EmailConfirmed = true
        };

        var result = await _userManager.CreateAsync(user, model.Password);
        if (!result.Succeeded)
        {
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }

            return View(model);
        }

        var role = model.AccountType == AccountType.Employer ? AppRoles.Employer : AppRoles.JobSeeker;
        await _userManager.AddToRoleAsync(user, role);

        if (model.AccountType == AccountType.Employer)
        {
            await _profiles.EnsureEmployerProfileAsync(user, model.BusinessName!.Trim());
        }
        else
        {
            await _profiles.EnsureSeekerProfileAsync(user);
        }

        await _signInManager.SignInAsync(user, isPersistent: false);
        _logger.LogInformation("Registered {Role} user {UserId}.", role, user.Id);

        return model.AccountType == AccountType.Employer
            ? RedirectToAction("Profile", "Employer")
            : RedirectToAction("Profile", "JobSeeker");
    }

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await _signInManager.SignOutAsync();
        return RedirectToAction("Index", "Home");
    }

    [HttpGet]
    public IActionResult AccessDenied() => View();

    private IActionResult RedirectToDashboard(ApplicationUser user) =>
        user.AccountType switch
        {
            AccountType.Admin => RedirectToAction("Index", "Admin"),
            AccountType.Employer => RedirectToAction("Index", "Employer"),
            _ => RedirectToAction("Index", "JobSeeker")
        };
}
