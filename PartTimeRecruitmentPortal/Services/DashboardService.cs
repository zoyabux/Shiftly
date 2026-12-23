using Microsoft.EntityFrameworkCore;
using PartTimeRecruitmentPortal.Data;
using PartTimeRecruitmentPortal.Models;
using PartTimeRecruitmentPortal.ViewModels;

namespace PartTimeRecruitmentPortal.Services;

public class DashboardService
{
    private readonly ApplicationDbContext _db;
    private readonly JobService _jobs;
    private readonly ApplicationService _applications;
    private readonly IMatchingService _matching;
    private readonly INotificationService _notifications;
    private readonly ProfileService _profiles;

    public DashboardService(
        ApplicationDbContext db,
        JobService jobs,
        ApplicationService applications,
        IMatchingService matching,
        INotificationService notifications,
        ProfileService profiles)
    {
        _db = db;
        _jobs = jobs;
        _applications = applications;
        _matching = matching;
        _notifications = notifications;
        _profiles = profiles;
    }

    public async Task<JobSeekerDashboardViewModel> GetSeekerDashboardAsync(string userId)
    {
        var seeker = await _profiles.GetSeekerByUserIdAsync(userId)
            ?? throw new InvalidOperationException("Complete your job seeker profile first.");

        await _jobs.ExpireOutdatedJobsAsync();
        var published = await _jobs.PublishedJobsQuery().ToListAsync();
        var savedIds = (await _db.SavedJobs.Where(s => s.JobSeekerProfileId == seeker.Id).Select(s => s.JobId).ToListAsync()).ToHashSet();

        var recommended = published
            .Select(j => _jobs.ToCard(j, seeker, savedIds.Contains(j.Id)))
            .OrderByDescending(j => j.Match?.Score ?? 0)
            .Take(6)
            .ToList();

        var savedJobs = await _db.SavedJobs
            .Where(s => s.JobSeekerProfileId == seeker.Id)
            .Include(s => s.Job).ThenInclude(j => j.EmployerProfile)
            .Include(s => s.Job).ThenInclude(j => j.JobCategory)
            .Include(s => s.Job).ThenInclude(j => j.RequiredSkills).ThenInclude(s => s.Skill)
            .OrderByDescending(s => s.SavedAtUtc)
            .Take(6)
            .ToListAsync();

        var applications = await _applications.GetSeekerApplicationsAsync(seeker.Id);
        var selectedJobIds = await _db.JobApplications
            .Where(a => a.JobSeekerProfileId == seeker.Id && a.Status == ApplicationStatus.Selected)
            .Select(a => a.JobId)
            .ToListAsync();
        var upcoming = published.Where(j => selectedJobIds.Contains(j.Id) && j.WorkStartDate >= DateOnly.FromDateTime(DateTime.Today))
            .Select(j => _jobs.ToCard(j, seeker, savedIds.Contains(j.Id)))
            .ToList();

        return new JobSeekerDashboardViewModel
        {
            FullName = seeker.FullName,
            ProfileCompletion = _matching.CalculateProfileCompletion(seeker),
            RecommendedJobs = recommended,
            SavedJobs = savedJobs.Select(s => _jobs.ToCard(s.Job, seeker, true)).ToList(),
            RecentApplications = applications.Take(5).ToList(),
            UpcomingShifts = upcoming,
            UnreadNotifications = await _notifications.GetUnreadCountAsync(userId)
        };
    }

    public async Task<EmployerDashboardViewModel> GetEmployerDashboardAsync(string userId)
    {
        var employer = await _profiles.GetEmployerByUserIdAsync(userId)
            ?? throw new InvalidOperationException("Complete your business profile first.");

        await _jobs.ExpireOutdatedJobsAsync();
        await _jobs.NotifyClosingSoonAsync();

        var jobs = await _db.Jobs.Where(j => j.EmployerProfileId == employer.Id).Include(j => j.Applications).ToListAsync();
        var pending = jobs.SelectMany(j => j.Applications).Count(a => a.Status is ApplicationStatus.Submitted or ApplicationStatus.UnderReview);

        return new EmployerDashboardViewModel
        {
            BusinessName = employer.BusinessName,
            ApprovalStatus = employer.ApprovalStatus,
            ActiveJobs = jobs.Count(j => j.Status == JobStatus.Published),
            TotalApplicants = jobs.Sum(j => j.Applications.Count),
            VacanciesFilled = jobs.Sum(j => j.FilledCount),
            PendingApplications = pending,
            JobsNeedingAttention = jobs.Where(j =>
                    j.Status == JobStatus.Draft ||
                    j.Applications.Any(a => a.Status is ApplicationStatus.Submitted or ApplicationStatus.UnderReview) ||
                    (j.Status == JobStatus.Published && j.ApplicationDeadlineUtc <= DateTime.UtcNow.AddHours(48)))
                .OrderBy(j => j.ApplicationDeadlineUtc)
                .Take(6)
                .ToList(),
            RecentJobs = jobs.OrderByDescending(j => j.UpdatedAtUtc).Take(6).ToList()
        };
    }

    public async Task<AdminDashboardViewModel> GetAdminDashboardAsync()
    {
        return new AdminDashboardViewModel
        {
            TotalUsers = await _db.Users.CountAsync(),
            TotalJobSeekers = await _db.JobSeekerProfiles.CountAsync(),
            TotalEmployers = await _db.EmployerProfiles.CountAsync(),
            PendingEmployers = await _db.EmployerProfiles.CountAsync(e => e.ApprovalStatus == EmployerApprovalStatus.Pending),
            ActiveJobs = await _db.Jobs.CountAsync(j => j.Status == JobStatus.Published),
            TotalApplications = await _db.JobApplications.CountAsync(),
            OpenReports = await _db.Reports.CountAsync(r => r.Status == ReportStatus.Open || r.Status == ReportStatus.InReview),
            SuspendedJobs = await _db.Jobs.CountAsync(j => j.Status == JobStatus.Suspended)
        };
    }

    public async Task<HomeIndexViewModel> GetHomeAsync(JobSeekerProfile? seeker)
    {
        await _jobs.ExpireOutdatedJobsAsync();
        var featured = await _jobs.PublishedJobsQuery()
            .OrderByDescending(j => j.PublishedAtUtc)
            .Take(6)
            .ToListAsync();

        return new HomeIndexViewModel
        {
            PublishedJobCount = await _jobs.PublishedJobsQuery().CountAsync(),
            EmployerCount = await _db.EmployerProfiles.CountAsync(e => e.ApprovalStatus == EmployerApprovalStatus.Approved),
            FeaturedJobs = featured.Select(j => _jobs.ToCard(j, seeker, false)).ToList(),
            Categories = await _db.JobCategories.Where(c => c.IsActive).OrderBy(c => c.Name).ToListAsync()
        };
    }
}
