using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PartTimeRecruitmentPortal.Data;
using PartTimeRecruitmentPortal.Models;
using PartTimeRecruitmentPortal.Services;
using PartTimeRecruitmentPortal.ViewModels;

namespace PartTimeRecruitmentPortal.Controllers;

public class JobsController : Controller
{
    private readonly JobService _jobs;
    private readonly ApplicationService _applications;
    private readonly ProfileService _profiles;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly ApplicationDbContext _db;
    private readonly IMatchingService _matching;

    public JobsController(
        JobService jobs,
        ApplicationService applications,
        ProfileService profiles,
        UserManager<ApplicationUser> userManager,
        ApplicationDbContext db,
        IMatchingService matching)
    {
        _jobs = jobs;
        _applications = applications;
        _profiles = profiles;
        _userManager = userManager;
        _db = db;
        _matching = matching;
    }

    public async Task<IActionResult> Index(JobSearchViewModel filter)
    {
        var seeker = await GetCurrentSeekerAsync();
        var result = await _jobs.SearchAsync(filter, seeker);
        return View(result);
    }

    public async Task<IActionResult> Details(int id)
    {
        var job = await _jobs.GetPublicJobAsync(id);
        if (job is null)
        {
            return NotFound();
        }

        var user = await _userManager.GetUserAsync(User);
        var seeker = user is null ? null : await _profiles.GetSeekerByUserIdAsync(user.Id);
        var isOwner = user is not null && job.EmployerProfile.UserId == user.Id;
        var isAdmin = User.IsInRole("Admin");
        var isPublic = job.Status == JobStatus.Published
                       && job.ApplicationDeadlineUtc >= DateTime.UtcNow
                       && job.EmployerProfile.ApprovalStatus == EmployerApprovalStatus.Approved;

        if (!isPublic && !isOwner && !isAdmin)
        {
            return NotFound();
        }

        var hasApplied = seeker is not null && await _db.JobApplications.AnyAsync(a => a.JobId == id && a.JobSeekerProfileId == seeker.Id);
        var isSaved = seeker is not null && await _db.SavedJobs.AnyAsync(s => s.JobId == id && s.JobSeekerProfileId == seeker.Id);
        var canApply = seeker is not null && isPublic && !hasApplied;
        string? blockReason = null;
        if (User.Identity?.IsAuthenticated != true)
        {
            blockReason = "Log in as a job seeker to apply.";
        }
        else if (seeker is null)
        {
            blockReason = "Only job seekers can apply for jobs.";
        }
        else if (hasApplied)
        {
            blockReason = "You have already applied for this job.";
        }
        else if (!isPublic)
        {
            blockReason = "This job is not open for applications.";
        }

        return View(new JobDetailsViewModel
        {
            Job = job,
            IsSaved = isSaved,
            HasApplied = hasApplied,
            CanApply = canApply,
            ApplyBlockReason = blockReason,
            Match = seeker is null ? null : _matching.Evaluate(job, seeker),
            IsOwner = isOwner
        });
    }

    public async Task<IActionResult> Employer(int id)
    {
        var employer = await _db.EmployerProfiles
            .Include(e => e.BusinessCategory)
            .Include(e => e.Jobs.Where(j => j.Status == JobStatus.Published))
            .ThenInclude(j => j.JobCategory)
            .FirstOrDefaultAsync(e => e.Id == id && e.ApprovalStatus == EmployerApprovalStatus.Approved);

        if (employer is null)
        {
            return NotFound();
        }

        return View(employer);
    }

    [Authorize(Roles = "JobSeeker")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Apply(ApplyJobViewModel model)
    {
        var seeker = await GetCurrentSeekerAsync();
        if (seeker is null)
        {
            return Challenge();
        }

        try
        {
            await _applications.ApplyAsync(seeker, model.JobId, model.CoverNote);
            TempData["Success"] = "Your application was submitted.";
        }
        catch (InvalidOperationException ex)
        {
            TempData["Error"] = ex.Message;
        }

        return RedirectToAction(nameof(Details), new { id = model.JobId });
    }

    [Authorize(Roles = "JobSeeker")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleSave(int id, string? returnUrl = null)
    {
        var seeker = await GetCurrentSeekerAsync();
        if (seeker is null)
        {
            return Challenge();
        }

        await _applications.ToggleSavedAsync(seeker, id);
        if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
        {
            return Redirect(returnUrl);
        }

        return RedirectToAction(nameof(Details), new { id });
    }

    [Authorize]
    [HttpGet]
    public IActionResult Report(ReportTargetType targetType, int targetId) =>
        View(new ReportInputViewModel { TargetType = targetType, TargetId = targetId });

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Report(ReportInputViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var user = await _userManager.GetUserAsync(User);
        if (user is null)
        {
            return Challenge();
        }

        _db.Reports.Add(new Report
        {
            ReporterUserId = user.Id,
            TargetType = model.TargetType,
            TargetId = model.TargetId,
            Reason = model.Reason.Trim(),
            Details = model.Details
        });
        await _db.SaveChangesAsync();
        TempData["Success"] = "Thank you. Your report was sent to the administrators.";
        return RedirectToAction(nameof(Index));
    }

    private async Task<JobSeekerProfile?> GetCurrentSeekerAsync()
    {
        if (User.Identity?.IsAuthenticated != true)
        {
            return null;
        }

        var user = await _userManager.GetUserAsync(User);
        return user is null ? null : await _profiles.GetSeekerByUserIdAsync(user.Id);
    }
}
