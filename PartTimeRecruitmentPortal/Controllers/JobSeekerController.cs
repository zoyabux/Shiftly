using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PartTimeRecruitmentPortal.Data;
using PartTimeRecruitmentPortal.Models;
using PartTimeRecruitmentPortal.Services;
using PartTimeRecruitmentPortal.ViewModels;

namespace PartTimeRecruitmentPortal.Controllers;

[Authorize(Roles = "JobSeeker")]
public class JobSeekerController : Controller
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly ProfileService _profiles;
    private readonly DashboardService _dashboards;
    private readonly ApplicationService _applications;
    private readonly ApplicationDbContext _db;
    private readonly JobService _jobs;

    public JobSeekerController(
        UserManager<ApplicationUser> userManager,
        ProfileService profiles,
        DashboardService dashboards,
        ApplicationService applications,
        ApplicationDbContext db,
        JobService jobs)
    {
        _userManager = userManager;
        _profiles = profiles;
        _dashboards = dashboards;
        _applications = applications;
        _db = db;
        _jobs = jobs;
    }

    public async Task<IActionResult> Index()
    {
        var user = await RequireUserAsync();
        await _profiles.EnsureSeekerProfileAsync(user);
        return View(await _dashboards.GetSeekerDashboardAsync(user.Id));
    }

    [HttpGet]
    public async Task<IActionResult> Profile()
    {
        var seeker = await RequireSeekerAsync();
        return View(await _profiles.BuildSeekerFormAsync(seeker));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Profile(JobSeekerProfileViewModel model)
    {
        var seeker = await RequireSeekerAsync();
        if (!ModelState.IsValid)
        {
            var rebuilt = await _profiles.BuildSeekerFormAsync(seeker);
            model.AvailableSkills = rebuilt.AvailableSkills;
            model.AvailableCategories = rebuilt.AvailableCategories;
            model.Education = rebuilt.Education;
            model.Experience = rebuilt.Experience;
            model.Availabilities = rebuilt.Availabilities;
            model.ExistingPhotoPath = rebuilt.ExistingPhotoPath;
            return View(model);
        }

        try
        {
            await _profiles.UpdateSeekerAsync(seeker, model);
            TempData["Success"] = "Profile saved.";
        }
        catch (InvalidOperationException ex)
        {
            TempData["Error"] = ex.Message;
        }

        return RedirectToAction(nameof(Profile));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddEducation(EducationInputViewModel model)
    {
        var seeker = await RequireSeekerAsync();
        if (ModelState.IsValid)
        {
            await _profiles.AddEducationAsync(seeker.Id, model);
        }

        return RedirectToAction(nameof(Profile));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteEducation(int id)
    {
        var seeker = await RequireSeekerAsync();
        await _profiles.DeleteEducationAsync(seeker.Id, id);
        return RedirectToAction(nameof(Profile));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddExperience(ExperienceInputViewModel model)
    {
        var seeker = await RequireSeekerAsync();
        if (ModelState.IsValid)
        {
            await _profiles.AddExperienceAsync(seeker.Id, model);
        }

        return RedirectToAction(nameof(Profile));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteExperience(int id)
    {
        var seeker = await RequireSeekerAsync();
        await _profiles.DeleteExperienceAsync(seeker.Id, id);
        return RedirectToAction(nameof(Profile));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddAvailability(AvailabilityInputViewModel model)
    {
        var seeker = await RequireSeekerAsync();
        try
        {
            await _profiles.AddAvailabilityAsync(seeker.Id, model);
        }
        catch (InvalidOperationException ex)
        {
            TempData["Error"] = ex.Message;
        }

        return RedirectToAction(nameof(Profile));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteAvailability(int id)
    {
        var seeker = await RequireSeekerAsync();
        await _profiles.DeleteAvailabilityAsync(seeker.Id, id);
        return RedirectToAction(nameof(Profile));
    }

    public async Task<IActionResult> Applications()
    {
        var seeker = await RequireSeekerAsync();
        return View(await _applications.GetSeekerApplicationsAsync(seeker.Id));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Withdraw(int id)
    {
        var seeker = await RequireSeekerAsync();
        try
        {
            await _applications.WithdrawAsync(seeker, id);
            TempData["Success"] = "Application withdrawn.";
        }
        catch (InvalidOperationException ex)
        {
            TempData["Error"] = ex.Message;
        }

        return RedirectToAction(nameof(Applications));
    }

    public async Task<IActionResult> SavedJobs()
    {
        var seeker = await RequireSeekerAsync();
        var saved = await _db.SavedJobs
            .Where(s => s.JobSeekerProfileId == seeker.Id)
            .Include(s => s.Job).ThenInclude(j => j.EmployerProfile)
            .Include(s => s.Job).ThenInclude(j => j.JobCategory)
            .Include(s => s.Job).ThenInclude(j => j.RequiredSkills).ThenInclude(s => s.Skill)
            .OrderByDescending(s => s.SavedAtUtc)
            .ToListAsync();

        return View(saved.Select(s => _jobs.ToCard(s.Job, seeker, true)).ToList());
    }

    private async Task<ApplicationUser> RequireUserAsync() =>
        await _userManager.GetUserAsync(User) ?? throw new InvalidOperationException("User not found.");

    private async Task<JobSeekerProfile> RequireSeekerAsync()
    {
        var user = await RequireUserAsync();
        await _profiles.EnsureSeekerProfileAsync(user);
        return await _profiles.GetSeekerByUserIdAsync(user.Id)
            ?? throw new InvalidOperationException("Profile not found.");
    }
}
