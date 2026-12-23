using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PartTimeRecruitmentPortal.Data;
using PartTimeRecruitmentPortal.Models;
using PartTimeRecruitmentPortal.Services;

namespace PartTimeRecruitmentPortal.Controllers;

[Authorize(Roles = "Admin")]
public class AdminController : Controller
{
    private readonly ApplicationDbContext _db;
    private readonly DashboardService _dashboards;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly INotificationService _notifications;

    public AdminController(
        ApplicationDbContext db,
        DashboardService dashboards,
        UserManager<ApplicationUser> userManager,
        INotificationService notifications)
    {
        _db = db;
        _dashboards = dashboards;
        _userManager = userManager;
        _notifications = notifications;
    }

    public async Task<IActionResult> Index() => View(await _dashboards.GetAdminDashboardAsync());

    public async Task<IActionResult> Users()
    {
        var users = await _db.Users.OrderByDescending(u => u.CreatedAtUtc).ToListAsync();
        return View(users);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleUser(string id)
    {
        var user = await _userManager.FindByIdAsync(id);
        if (user is null)
        {
            return NotFound();
        }

        if (user.AccountType == AccountType.Admin)
        {
            TempData["Error"] = "Administrator accounts cannot be deactivated here.";
            return RedirectToAction(nameof(Users));
        }

        user.IsActive = !user.IsActive;
        await _userManager.UpdateAsync(user);
        TempData["Success"] = user.IsActive ? "User reactivated." : "User deactivated.";
        return RedirectToAction(nameof(Users));
    }

    public async Task<IActionResult> Employers()
    {
        var employers = await _db.EmployerProfiles.Include(e => e.User).Include(e => e.BusinessCategory)
            .OrderBy(e => e.ApprovalStatus).ThenBy(e => e.BusinessName).ToListAsync();
        return View(employers);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ReviewEmployer(int id, EmployerApprovalStatus status, string? note)
    {
        var employer = await _db.EmployerProfiles.FindAsync(id);
        if (employer is null)
        {
            return NotFound();
        }

        employer.ApprovalStatus = status;
        employer.ModerationNote = note;
        employer.ReviewedAtUtc = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        await _notifications.NotifyAsync(
            employer.UserId,
            "Business account update",
            $"Your business account is now {status}.",
            NotificationType.EmployerModerated,
            "/Employer/Profile");

        TempData["Success"] = "Employer status updated.";
        return RedirectToAction(nameof(Employers));
    }

    public async Task<IActionResult> Jobs()
    {
        var jobs = await _db.Jobs.Include(j => j.EmployerProfile).Include(j => j.JobCategory)
            .OrderByDescending(j => j.UpdatedAtUtc).ToListAsync();
        return View(jobs);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ModerateJob(int id, JobStatus status, string? note)
    {
        var job = await _db.Jobs.Include(j => j.EmployerProfile).FirstOrDefaultAsync(j => j.Id == id);
        if (job is null)
        {
            return NotFound();
        }

        job.Status = status;
        job.ModerationNote = note;
        job.UpdatedAtUtc = DateTime.UtcNow;
        if (status == JobStatus.Published)
        {
            job.PublishedAtUtc ??= DateTime.UtcNow;
        }

        await _db.SaveChangesAsync();
        await _notifications.NotifyAsync(
            job.EmployerProfile.UserId,
            "Job listing update",
            $"{job.Title} is now {status}.",
            NotificationType.JobModerated,
            $"/Employer/EditJob/{job.Id}");

        TempData["Success"] = "Job moderation saved.";
        return RedirectToAction(nameof(Jobs));
    }

    public async Task<IActionResult> Categories()
    {
        ViewBag.SkillCategories = await _db.SkillCategories.Include(c => c.Skills).OrderBy(c => c.Name).ToListAsync();
        return View(await _db.JobCategories.OrderBy(c => c.Name).ToListAsync());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveCategory(int? id, string name, string? description, bool isActive = true)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            TempData["Error"] = "Category name is required.";
            return RedirectToAction(nameof(Categories));
        }

        if (id is int categoryId)
        {
            var category = await _db.JobCategories.FindAsync(categoryId);
            if (category is null) return NotFound();
            category.Name = name.Trim();
            category.Description = description;
            category.IsActive = isActive;
        }
        else
        {
            _db.JobCategories.Add(new JobCategory { Name = name.Trim(), Description = description, IsActive = isActive });
        }

        await _db.SaveChangesAsync();
        TempData["Success"] = "Category saved.";
        return RedirectToAction(nameof(Categories));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveSkill(int? id, int skillCategoryId, string name, bool isActive = true)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            TempData["Error"] = "Skill name is required.";
            return RedirectToAction(nameof(Categories));
        }

        if (id is int skillId)
        {
            var skill = await _db.Skills.FindAsync(skillId);
            if (skill is null) return NotFound();
            skill.Name = name.Trim();
            skill.SkillCategoryId = skillCategoryId;
            skill.IsActive = isActive;
        }
        else
        {
            _db.Skills.Add(new Skill { Name = name.Trim(), SkillCategoryId = skillCategoryId, IsActive = isActive });
        }

        await _db.SaveChangesAsync();
        TempData["Success"] = "Skill saved.";
        return RedirectToAction(nameof(Categories));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveSkillCategory(string name)
    {
        if (!string.IsNullOrWhiteSpace(name))
        {
            _db.SkillCategories.Add(new SkillCategory { Name = name.Trim() });
            await _db.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Categories));
    }

    public async Task<IActionResult> Applications()
    {
        var applications = await _db.JobApplications
            .Include(a => a.Job).ThenInclude(j => j.EmployerProfile)
            .Include(a => a.JobSeekerProfile)
            .OrderByDescending(a => a.AppliedAtUtc)
            .Take(200)
            .ToListAsync();
        return View(applications);
    }

    public async Task<IActionResult> Reports()
    {
        var reports = await _db.Reports.Include(r => r.ReporterUser).OrderBy(r => r.Status).ThenByDescending(r => r.CreatedAtUtc).ToListAsync();
        return View(reports);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ResolveReport(int id, ReportStatus status, string? note)
    {
        var report = await _db.Reports.FindAsync(id);
        if (report is null)
        {
            return NotFound();
        }

        var admin = await _userManager.GetUserAsync(User);
        report.Status = status;
        report.ResolutionNote = note;
        report.ResolvedByUserId = admin?.Id;
        report.ResolvedAtUtc = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        TempData["Success"] = "Report updated.";
        return RedirectToAction(nameof(Reports));
    }
}
