using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using PartTimeRecruitmentPortal.Data;
using PartTimeRecruitmentPortal.Helpers;
using PartTimeRecruitmentPortal.Models;
using PartTimeRecruitmentPortal.ViewModels;

namespace PartTimeRecruitmentPortal.Services;

public class ApplicationService
{
    private readonly ApplicationDbContext _db;
    private readonly INotificationService _notifications;
    private readonly IMatchingService _matching;
    private readonly RecruitmentOptions _options;

    public ApplicationService(
        ApplicationDbContext db,
        INotificationService notifications,
        IMatchingService matching,
        IOptions<RecruitmentOptions> options)
    {
        _db = db;
        _notifications = notifications;
        _matching = matching;
        _options = options.Value;
    }

    public async Task ApplyAsync(JobSeekerProfile seeker, int jobId, string? coverNote)
    {
        var job = await _db.Jobs
            .Include(j => j.EmployerProfile)
            .FirstOrDefaultAsync(j => j.Id == jobId)
            ?? throw new InvalidOperationException("Job not found.");

        if (job.Status != JobStatus.Published || job.ApplicationDeadlineUtc < DateTime.UtcNow)
        {
            throw new InvalidOperationException("This job is not open for applications.");
        }

        if (job.EmployerProfile.ApprovalStatus != EmployerApprovalStatus.Approved)
        {
            throw new InvalidOperationException("This employer is not currently accepting applications.");
        }

        if (_options.EnableMinimumAge && job.MinimumAge is int minAge)
        {
            if (seeker.DateOfBirth is null)
            {
                throw new InvalidOperationException("Add your date of birth to your profile before applying for age-restricted jobs.");
            }

            var age = CalculateAge(seeker.DateOfBirth.Value);
            if (age < minAge)
            {
                throw new InvalidOperationException($"This job requires applicants to be at least {minAge}.");
            }
        }

        var exists = await _db.JobApplications.AnyAsync(a => a.JobId == jobId && a.JobSeekerProfileId == seeker.Id);
        if (exists)
        {
            throw new InvalidOperationException("You have already applied for this job.");
        }

        var application = new JobApplication
        {
            JobId = jobId,
            JobSeekerProfileId = seeker.Id,
            CoverNote = coverNote,
            Status = ApplicationStatus.Submitted,
            AppliedAtUtc = DateTime.UtcNow,
            UpdatedAtUtc = DateTime.UtcNow
        };
        _db.JobApplications.Add(application);
        await _db.SaveChangesAsync();

        _db.ApplicationStatusHistories.Add(new ApplicationStatusHistory
        {
            JobApplicationId = application.Id,
            ToStatus = ApplicationStatus.Submitted,
            ChangedByUserId = seeker.UserId,
            Note = "Application submitted."
        });
        await _db.SaveChangesAsync();

        await _notifications.NotifyAsync(seeker.UserId, "Application submitted", $"Your application for {job.Title} was submitted.", NotificationType.ApplicationSubmitted, "/JobSeeker/Applications");
        await _notifications.NotifyAsync(job.EmployerProfile.UserId, "New applicant", $"{seeker.FullName} applied for {job.Title}.", NotificationType.NewApplicant, $"/Employer/Applicants/{job.Id}");
    }

    public async Task WithdrawAsync(JobSeekerProfile seeker, int applicationId)
    {
        var application = await _db.JobApplications.Include(a => a.Job)
            .FirstOrDefaultAsync(a => a.Id == applicationId && a.JobSeekerProfileId == seeker.Id)
            ?? throw new InvalidOperationException("Application not found.");

        if (!CanWithdraw(application.Status))
        {
            throw new InvalidOperationException("This application can no longer be withdrawn.");
        }

        await ChangeStatusInternalAsync(application, ApplicationStatus.Withdrawn, seeker.UserId, "Withdrawn by the applicant.");
    }

    public async Task UpdateStatusAsync(EmployerProfile employer, int applicationId, ApplicationStatus status, string? note)
    {
        var application = await _db.JobApplications
            .Include(a => a.Job)
            .Include(a => a.JobSeekerProfile)
            .FirstOrDefaultAsync(a => a.Id == applicationId && a.Job.EmployerProfileId == employer.Id)
            ?? throw new InvalidOperationException("Application not found.");

        if (application.Status is ApplicationStatus.Withdrawn or ApplicationStatus.Rejected or ApplicationStatus.Selected)
        {
            throw new InvalidOperationException("This application is already closed.");
        }

        if (status is ApplicationStatus.Submitted or ApplicationStatus.Withdrawn)
        {
            throw new InvalidOperationException("Employers cannot set that status.");
        }

        await ChangeStatusInternalAsync(application, status, employer.UserId, note);

        if (status == ApplicationStatus.Selected)
        {
            application.Job.FilledCount += 1;
            if (application.Job.FilledCount >= application.Job.Vacancies)
            {
                application.Job.Status = JobStatus.Filled;
            }
            await _db.SaveChangesAsync();
        }

        var title = status switch
        {
            ApplicationStatus.Shortlisted => "Application shortlisted",
            ApplicationStatus.Selected => "You were selected",
            ApplicationStatus.Rejected => "Application update",
            _ => "Application status updated"
        };
        await _notifications.NotifyAsync(
            application.JobSeekerProfile.UserId,
            title,
            $"Your application for {application.Job.Title} is now {status}.",
            NotificationType.ApplicationStatusChanged,
            "/JobSeeker/Applications");
    }

    public async Task ToggleSavedAsync(JobSeekerProfile seeker, int jobId)
    {
        var existing = await _db.SavedJobs.FindAsync(seeker.Id, jobId);
        if (existing is null)
        {
            var jobExists = await _db.Jobs.AnyAsync(j => j.Id == jobId);
            if (!jobExists)
            {
                throw new InvalidOperationException("Job not found.");
            }

            _db.SavedJobs.Add(new SavedJob { JobSeekerProfileId = seeker.Id, JobId = jobId });
        }
        else
        {
            _db.SavedJobs.Remove(existing);
        }

        await _db.SaveChangesAsync();
    }

    public async Task<IReadOnlyList<ApplicationHistoryItemViewModel>> GetSeekerApplicationsAsync(int seekerId)
    {
        var applications = await _db.JobApplications
            .Include(a => a.Job).ThenInclude(j => j.EmployerProfile)
            .Include(a => a.StatusHistory)
            .Where(a => a.JobSeekerProfileId == seekerId)
            .OrderByDescending(a => a.AppliedAtUtc)
            .ToListAsync();

        return applications.Select(a => new ApplicationHistoryItemViewModel
        {
            ApplicationId = a.Id,
            JobId = a.JobId,
            JobTitle = a.Job.Title,
            BusinessName = a.Job.EmployerProfile.BusinessName,
            Status = a.Status,
            AppliedAtUtc = a.AppliedAtUtc,
            UpdatedAtUtc = a.UpdatedAtUtc,
            CanWithdraw = CanWithdraw(a.Status),
            History = a.StatusHistory.OrderBy(h => h.ChangedAtUtc).ToList()
        }).ToList();
    }

    public async Task<IReadOnlyList<ApplicantListItemViewModel>> GetApplicantsAsync(EmployerProfile employer, int jobId)
    {
        var job = await _db.Jobs
            .Include(j => j.RequiredSkills).ThenInclude(s => s.Skill)
            .Include(j => j.JobCategory)
            .FirstOrDefaultAsync(j => j.Id == jobId && j.EmployerProfileId == employer.Id)
            ?? throw new InvalidOperationException("Job not found.");

        var applications = await _db.JobApplications
            .Include(a => a.JobSeekerProfile).ThenInclude(p => p.Skills).ThenInclude(s => s.Skill)
            .Include(a => a.JobSeekerProfile).ThenInclude(p => p.Availabilities)
            .Include(a => a.JobSeekerProfile).ThenInclude(p => p.PreferredLocations)
            .Include(a => a.JobSeekerProfile).ThenInclude(p => p.PreferredCategories)
            .Where(a => a.JobId == jobId)
            .OrderByDescending(a => a.AppliedAtUtc)
            .ToListAsync();

        return applications.Select(a => new ApplicantListItemViewModel
        {
            ApplicationId = a.Id,
            JobSeekerProfileId = a.JobSeekerProfileId,
            FullName = a.JobSeekerProfile.FullName,
            Location = a.JobSeekerProfile.Location,
            Bio = a.JobSeekerProfile.Bio,
            Status = a.Status,
            AppliedAtUtc = a.AppliedAtUtc,
            Skills = a.JobSeekerProfile.Skills.Select(s => s.Skill.Name).ToList(),
            Match = _matching.Evaluate(job, a.JobSeekerProfile)
        }).ToList();
    }

    public static bool CanWithdraw(ApplicationStatus status) =>
        status is ApplicationStatus.Submitted or ApplicationStatus.UnderReview or ApplicationStatus.Shortlisted;

    private async Task ChangeStatusInternalAsync(JobApplication application, ApplicationStatus status, string userId, string? note)
    {
        var from = application.Status;
        application.Status = status;
        application.UpdatedAtUtc = DateTime.UtcNow;
        _db.ApplicationStatusHistories.Add(new ApplicationStatusHistory
        {
            JobApplicationId = application.Id,
            FromStatus = from,
            ToStatus = status,
            ChangedByUserId = userId,
            Note = note
        });
        await _db.SaveChangesAsync();
    }

    private static int CalculateAge(DateOnly dateOfBirth)
    {
        var today = DateOnly.FromDateTime(DateTime.Today);
        var age = today.Year - dateOfBirth.Year;
        if (dateOfBirth > today.AddYears(-age))
        {
            age--;
        }

        return age;
    }
}
