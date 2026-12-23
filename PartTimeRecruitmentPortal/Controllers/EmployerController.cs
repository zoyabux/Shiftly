using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using PartTimeRecruitmentPortal.Data;
using PartTimeRecruitmentPortal.Helpers;
using PartTimeRecruitmentPortal.Models;
using PartTimeRecruitmentPortal.Services;
using PartTimeRecruitmentPortal.ViewModels;

namespace PartTimeRecruitmentPortal.Controllers;

[Authorize(Roles = "Employer")]
public class EmployerController : Controller
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly ProfileService _profiles;
    private readonly DashboardService _dashboards;
    private readonly JobService _jobs;
    private readonly ApplicationService _applications;
    private readonly ApplicationDbContext _db;
    private readonly RecruitmentOptions _options;

    public EmployerController(
        UserManager<ApplicationUser> userManager,
        ProfileService profiles,
        DashboardService dashboards,
        JobService jobs,
        ApplicationService applications,
        ApplicationDbContext db,
        IOptions<RecruitmentOptions> options)
    {
        _userManager = userManager;
        _profiles = profiles;
        _dashboards = dashboards;
        _jobs = jobs;
        _applications = applications;
        _db = db;
        _options = options.Value;
    }

    public async Task<IActionResult> Index()
    {
        var user = await RequireUserAsync();
        return View(await _dashboards.GetEmployerDashboardAsync(user.Id));
    }

    [HttpGet]
    public async Task<IActionResult> Profile()
    {
        var employer = await RequireEmployerAsync();
        return View(new EmployerProfileViewModel
        {
            Id = employer.Id,
            BusinessName = employer.BusinessName,
            BusinessCategoryId = employer.BusinessCategoryId,
            Description = employer.Description,
            Address = employer.Address,
            Location = employer.Location,
            ContactPerson = employer.ContactPerson,
            ContactEmail = employer.ContactEmail,
            Phone = employer.Phone,
            Website = employer.Website,
            SocialLink = employer.SocialLink,
            ApprovalStatus = employer.ApprovalStatus,
            ModerationNote = employer.ModerationNote,
            Categories = await _db.JobCategories.Where(c => c.IsActive).OrderBy(c => c.Name).ToListAsync()
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Profile(EmployerProfileViewModel model)
    {
        var employer = await RequireEmployerAsync();
        if (!ModelState.IsValid)
        {
            model.Categories = await _db.JobCategories.Where(c => c.IsActive).OrderBy(c => c.Name).ToListAsync();
            model.ApprovalStatus = employer.ApprovalStatus;
            return View(model);
        }

        await _profiles.UpdateEmployerAsync(employer, model);
        TempData["Success"] = "Business profile saved.";
        return RedirectToAction(nameof(Profile));
    }

    public async Task<IActionResult> Jobs()
    {
        var employer = await RequireEmployerAsync();
        var jobs = await _db.Jobs
            .Include(j => j.JobCategory)
            .Include(j => j.Applications)
            .Where(j => j.EmployerProfileId == employer.Id)
            .OrderByDescending(j => j.UpdatedAtUtc)
            .ToListAsync();
        return View(jobs);
    }

    [HttpGet]
    public async Task<IActionResult> CreateJob()
    {
        await RequireEmployerAsync();
        return View("EditJob", await EmptyJobFormAsync());
    }

    [HttpGet]
    public async Task<IActionResult> EditJob(int id)
    {
        var employer = await RequireEmployerAsync();
        var job = await _db.Jobs.Include(j => j.RequiredSkills).FirstOrDefaultAsync(j => j.Id == id && j.EmployerProfileId == employer.Id);
        if (job is null)
        {
            return NotFound();
        }

        var categories = await _db.JobCategories.Where(c => c.IsActive).OrderBy(c => c.Name).ToListAsync();
        var skills = await _db.Skills.Where(s => s.IsActive).OrderBy(s => s.Name).ToListAsync();
        return View(JobService.ToEditModel(job, categories, skills, _options.EnableMinimumAge));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditJob(JobEditViewModel model)
    {
        var employer = await RequireEmployerAsync();
        if (!ModelState.IsValid)
        {
            model.Categories = await _db.JobCategories.Where(c => c.IsActive).OrderBy(c => c.Name).ToListAsync();
            model.Skills = await _db.Skills.Where(s => s.IsActive).OrderBy(s => s.Name).ToListAsync();
            model.EnableMinimumAge = _options.EnableMinimumAge;
            return View(model);
        }

        try
        {
            var job = await _jobs.CreateOrUpdateAsync(employer, model);
            TempData["Success"] = "Job saved.";
            return RedirectToAction(nameof(EditJob), new { id = job.Id });
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            model.Categories = await _db.JobCategories.Where(c => c.IsActive).OrderBy(c => c.Name).ToListAsync();
            model.Skills = await _db.Skills.Where(s => s.IsActive).OrderBy(s => s.Name).ToListAsync();
            model.EnableMinimumAge = _options.EnableMinimumAge;
            return View(model);
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangeJobStatus(int id, JobStatus status)
    {
        var employer = await RequireEmployerAsync();
        try
        {
            await _jobs.ChangeStatusAsync(employer, id, status);
            TempData["Success"] = $"Job status updated to {status}.";
        }
        catch (InvalidOperationException ex)
        {
            TempData["Error"] = ex.Message;
        }

        return RedirectToAction(nameof(Jobs));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteJob(int id)
    {
        var employer = await RequireEmployerAsync();
        try
        {
            await _jobs.DeleteDraftAsync(employer, id);
            TempData["Success"] = "Draft job deleted.";
        }
        catch (InvalidOperationException ex)
        {
            TempData["Error"] = ex.Message;
        }

        return RedirectToAction(nameof(Jobs));
    }

    public async Task<IActionResult> Applicants(int id)
    {
        var employer = await RequireEmployerAsync();
        try
        {
            ViewBag.JobId = id;
            ViewBag.JobTitle = await _db.Jobs.Where(j => j.Id == id && j.EmployerProfileId == employer.Id).Select(j => j.Title).FirstOrDefaultAsync();
            return View(await _applications.GetApplicantsAsync(employer, id));
        }
        catch (InvalidOperationException)
        {
            return NotFound();
        }
    }

    public async Task<IActionResult> ApplicantProfile(int id)
    {
        var employer = await RequireEmployerAsync();
        var application = await _db.JobApplications
            .Include(a => a.Job)
            .Include(a => a.JobSeekerProfile).ThenInclude(p => p.Skills).ThenInclude(s => s.Skill)
            .Include(a => a.JobSeekerProfile).ThenInclude(p => p.Education)
            .Include(a => a.JobSeekerProfile).ThenInclude(p => p.Experience)
            .Include(a => a.JobSeekerProfile).ThenInclude(p => p.Availabilities)
            .Include(a => a.StatusHistory)
            .FirstOrDefaultAsync(a => a.Id == id && a.Job.EmployerProfileId == employer.Id);

        if (application is null)
        {
            return NotFound();
        }

        return View(application);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateApplicationStatus(int applicationId, int jobId, ApplicationStatus status, string? note)
    {
        var employer = await RequireEmployerAsync();
        try
        {
            await _applications.UpdateStatusAsync(employer, applicationId, status, note);
            TempData["Success"] = "Applicant status updated.";
        }
        catch (InvalidOperationException ex)
        {
            TempData["Error"] = ex.Message;
        }

        return RedirectToAction(nameof(Applicants), new { id = jobId });
    }

    private async Task<JobEditViewModel> EmptyJobFormAsync() => new()
    {
        Categories = await _db.JobCategories.Where(c => c.IsActive).OrderBy(c => c.Name).ToListAsync(),
        Skills = await _db.Skills.Where(s => s.IsActive).OrderBy(s => s.Name).ToListAsync(),
        EnableMinimumAge = _options.EnableMinimumAge,
        Currency = _options.DefaultCurrency,
        MinimumAge = _options.EnableMinimumAge ? _options.DefaultMinimumAge : null
    };

    private async Task<ApplicationUser> RequireUserAsync() =>
        await _userManager.GetUserAsync(User) ?? throw new InvalidOperationException("User not found.");

    private async Task<EmployerProfile> RequireEmployerAsync()
    {
        var user = await RequireUserAsync();
        return await _profiles.GetEmployerByUserIdAsync(user.Id)
            ?? throw new InvalidOperationException("Business profile not found.");
    }
}
