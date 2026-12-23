using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using PartTimeRecruitmentPortal.Data;
using PartTimeRecruitmentPortal.Helpers;
using PartTimeRecruitmentPortal.Models;
using PartTimeRecruitmentPortal.ViewModels;

namespace PartTimeRecruitmentPortal.Services;

public class JobService
{
    private readonly ApplicationDbContext _db;
    private readonly IMatchingService _matching;
    private readonly INotificationService _notifications;
    private readonly RecruitmentOptions _options;
    private readonly ILogger<JobService> _logger;

    public JobService(
        ApplicationDbContext db,
        IMatchingService matching,
        INotificationService notifications,
        IOptions<RecruitmentOptions> options,
        ILogger<JobService> logger)
    {
        _db = db;
        _matching = matching;
        _notifications = notifications;
        _options = options.Value;
        _logger = logger;
    }

    public async Task ExpireOutdatedJobsAsync()
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var now = DateTime.UtcNow;
        var expired = await _db.Jobs
            .Where(j => (j.Status == JobStatus.Published || j.Status == JobStatus.Paused)
                        && (j.WorkEndDate < today || j.ApplicationDeadlineUtc < now))
            .ToListAsync();

        foreach (var job in expired)
        {
            job.Status = JobStatus.Expired;
            job.UpdatedAtUtc = now;
        }

        if (expired.Count > 0)
        {
            await _db.SaveChangesAsync();
        }
    }

    public IQueryable<Job> PublishedJobsQuery()
    {
        var now = DateTime.UtcNow;
        var query = _db.Jobs
            .Include(j => j.EmployerProfile).ThenInclude(e => e.User)
            .Include(j => j.JobCategory)
            .Include(j => j.RequiredSkills).ThenInclude(s => s.Skill)
            .Where(j => j.Status == JobStatus.Published
                        && j.ApplicationDeadlineUtc >= now
                        && j.EmployerProfile.ApprovalStatus == EmployerApprovalStatus.Approved
                        && j.EmployerProfile.User.IsActive);

        return query;
    }

    public async Task<JobSearchViewModel> SearchAsync(JobSearchViewModel filter, JobSeekerProfile? seeker)
    {
        await ExpireOutdatedJobsAsync();

        filter.Page = Math.Max(filter.Page, 1);
        filter.PageSize = _options.JobPageSize;
        filter.Categories = await _db.JobCategories.Where(c => c.IsActive).OrderBy(c => c.Name).ToListAsync();
        filter.Skills = await _db.Skills.Where(s => s.IsActive).OrderBy(s => s.Name).ToListAsync();

        var query = PublishedJobsQuery();

        if (!string.IsNullOrWhiteSpace(filter.Keyword))
        {
            var keyword = filter.Keyword.Trim();
            query = query.Where(j => j.Title.Contains(keyword) || j.Description.Contains(keyword) || j.EmployerProfile.BusinessName.Contains(keyword));
        }

        if (filter.SkillId is int skillId)
        {
            query = query.Where(j => j.RequiredSkills.Any(s => s.SkillId == skillId));
        }

        if (!string.IsNullOrWhiteSpace(filter.Location))
        {
            var location = filter.Location.Trim();
            query = query.Where(j => j.Location.Contains(location));
        }

        if (filter.CategoryId is int categoryId)
        {
            query = query.Where(j => j.JobCategoryId == categoryId);
        }

        if (filter.Date is DateOnly date)
        {
            query = query.Where(j => j.WorkStartDate <= date && j.WorkEndDate >= date);
        }

        if (filter.DayOfWeek is DayOfWeek dayOfWeek)
        {
            query = query.Where(j =>
                j.WorkPattern.HasFlag(WorkPattern.Flexible) ||
                (dayOfWeek == System.DayOfWeek.Saturday || dayOfWeek == System.DayOfWeek.Sunday
                    ? j.WorkPattern.HasFlag(WorkPattern.Weekend) || j.WorkStartDate <= j.WorkEndDate
                    : j.WorkPattern.HasFlag(WorkPattern.Weekday) || j.WorkPattern == WorkPattern.None));
        }

        if (filter.MinPay is decimal minPay)
        {
            query = query.Where(j => j.PayAmount >= minPay);
        }

        if (filter.MaxPay is decimal maxPay)
        {
            query = query.Where(j => j.PayAmount <= maxPay);
        }

        if (filter.JobType is WorkPattern jobType && jobType != WorkPattern.None)
        {
            query = query.Where(j => (j.WorkPattern & jobType) != 0);
        }

        if (filter.DemandReason is DemandReason reason)
        {
            query = query.Where(j => j.DemandReason == reason);
        }

        query = filter.Shift switch
        {
            ShiftPeriod.Morning => query.Where(j => j.ShiftStartTime >= new TimeOnly(5, 0) && j.ShiftStartTime < new TimeOnly(12, 0)),
            ShiftPeriod.Afternoon => query.Where(j => j.ShiftStartTime >= new TimeOnly(12, 0) && j.ShiftStartTime < new TimeOnly(17, 0)),
            ShiftPeriod.Evening => query.Where(j => j.ShiftStartTime >= new TimeOnly(17, 0) && j.ShiftStartTime < new TimeOnly(22, 0) || j.WorkPattern.HasFlag(WorkPattern.Evening)),
            ShiftPeriod.Overnight => query.Where(j => j.ShiftEndTime <= j.ShiftStartTime || j.WorkPattern.HasFlag(WorkPattern.Overnight)),
            _ => query
        };

        var jobs = await query.ToListAsync();

        if (filter.DayOfWeek is DayOfWeek requiredDay)
        {
            jobs = jobs.Where(j => DateRangeContainsDay(j.WorkStartDate, j.WorkEndDate, requiredDay)).ToList();
        }

        var savedIds = seeker is null
            ? new HashSet<int>()
            : (await _db.SavedJobs.Where(s => s.JobSeekerProfileId == seeker.Id).Select(s => s.JobId).ToListAsync()).ToHashSet();

        var cards = jobs.Select(job => ToCard(job, seeker, savedIds.Contains(job.Id))).ToList();

        cards = filter.Sort switch
        {
            "pay" => cards.OrderByDescending(c => c.PayAmount).ToList(),
            "relevance" when seeker is not null => cards.OrderByDescending(c => c.Match?.Score ?? 0).ThenByDescending(c => c.Id).ToList(),
            _ => cards.OrderByDescending(c => c.Id).ToList()
        };

        filter.TotalCount = cards.Count;
        filter.Jobs = cards.Skip((filter.Page - 1) * filter.PageSize).Take(filter.PageSize).ToList();
        return filter;
    }

    public async Task<Job?> GetPublicJobAsync(int id)
    {
        await ExpireOutdatedJobsAsync();
        return await _db.Jobs
            .Include(j => j.EmployerProfile).ThenInclude(e => e.BusinessCategory)
            .Include(j => j.JobCategory)
            .Include(j => j.RequiredSkills).ThenInclude(s => s.Skill)
            .FirstOrDefaultAsync(j => j.Id == id);
    }

    public JobCardViewModel ToCard(Job job, JobSeekerProfile? seeker, bool isSaved)
    {
        return new JobCardViewModel
        {
            Id = job.Id,
            Title = job.Title,
            BusinessName = job.EmployerProfile.BusinessName,
            Location = job.Location,
            CategoryName = job.JobCategory.Name,
            WorkStartDate = job.WorkStartDate,
            WorkEndDate = job.WorkEndDate,
            ShiftStartTime = job.ShiftStartTime,
            ShiftEndTime = job.ShiftEndTime,
            PayType = job.PayType,
            PayAmount = job.PayAmount,
            Currency = job.Currency,
            ApplicationDeadlineUtc = job.ApplicationDeadlineUtc,
            WorkPattern = job.WorkPattern,
            DemandReason = job.DemandReason,
            Skills = job.RequiredSkills.Select(s => s.Skill.Name).ToList(),
            IsSaved = isSaved,
            Match = seeker is null ? null : _matching.Evaluate(job, seeker)
        };
    }

    public async Task<Job> CreateOrUpdateAsync(EmployerProfile employer, JobEditViewModel model)
    {
        if (model.WorkEndDate < model.WorkStartDate)
        {
            throw new InvalidOperationException("The work end date must be on or after the start date.");
        }

        if (model.ApplicationDeadline.ToUniversalTime() <= DateTime.UtcNow && model.Id == 0)
        {
            throw new InvalidOperationException("The application deadline must be in the future.");
        }

        Job job;
        if (model.Id == 0)
        {
            job = new Job { EmployerProfileId = employer.Id, CreatedAtUtc = DateTime.UtcNow };
            _db.Jobs.Add(job);
        }
        else
        {
            job = await _db.Jobs.Include(j => j.RequiredSkills)
                .FirstOrDefaultAsync(j => j.Id == model.Id && j.EmployerProfileId == employer.Id)
                ?? throw new InvalidOperationException("Job not found.");

            if (job.Status is JobStatus.Closed or JobStatus.Filled or JobStatus.Expired)
            {
                throw new InvalidOperationException("Closed, filled, or expired jobs cannot be edited.");
            }
        }

        job.Title = model.Title.Trim();
        job.Description = model.Description.Trim();
        job.Responsibilities = model.Responsibilities;
        job.EligibilityRequirements = model.EligibilityRequirements;
        job.JobCategoryId = model.JobCategoryId;
        job.Vacancies = model.Vacancies;
        job.Location = model.Location.Trim();
        job.Address = model.Address;
        job.WorkStartDate = model.WorkStartDate;
        job.WorkEndDate = model.WorkEndDate;
        job.ShiftStartTime = model.ShiftStartTime;
        job.ShiftEndTime = model.ShiftEndTime;
        job.WorkPattern = BuildPattern(model);
        job.DemandReason = model.DemandReason;
        job.PayType = model.PayType;
        job.PayAmount = model.PayAmount;
        job.Currency = string.IsNullOrWhiteSpace(model.Currency) ? _options.DefaultCurrency : model.Currency.Trim().ToUpperInvariant();
        job.ExperienceLevel = model.ExperienceLevel;
        job.MinimumAge = _options.EnableMinimumAge ? model.MinimumAge : null;
        job.ApplicationDeadlineUtc = DateTime.SpecifyKind(model.ApplicationDeadline, DateTimeKind.Local).ToUniversalTime();
        job.UpdatedAtUtc = DateTime.UtcNow;

        await _db.SaveChangesAsync();

        var existingSkills = await _db.JobSkills.Where(s => s.JobId == job.Id).ToListAsync();
        _db.JobSkills.RemoveRange(existingSkills);
        foreach (var skillId in model.SelectedSkillIds.Distinct())
        {
            _db.JobSkills.Add(new JobSkill { JobId = job.Id, SkillId = skillId });
        }

        await _db.SaveChangesAsync();
        _logger.LogInformation("Employer {EmployerId} saved job {JobId}", employer.Id, job.Id);
        return job;
    }

    public async Task ChangeStatusAsync(EmployerProfile employer, int jobId, JobStatus status)
    {
        var job = await _db.Jobs.FirstOrDefaultAsync(j => j.Id == jobId && j.EmployerProfileId == employer.Id)
            ?? throw new InvalidOperationException("Job not found.");

        if (job.Status == JobStatus.Suspended)
        {
            throw new InvalidOperationException("This listing was suspended by an administrator.");
        }

        if (status == JobStatus.Published)
        {
            if (employer.ApprovalStatus != EmployerApprovalStatus.Approved)
            {
                throw new InvalidOperationException("Your business must be approved before publishing jobs.");
            }

            if (_options.EnableJobModeration && job.PublishedAtUtc is null)
            {
                job.Status = JobStatus.Draft;
                job.ModerationNote = "Waiting for administrator approval.";
            }
            else
            {
                job.Status = JobStatus.Published;
                job.PublishedAtUtc ??= DateTime.UtcNow;
            }
        }
        else
        {
            job.Status = status;
        }

        job.UpdatedAtUtc = DateTime.UtcNow;
        await _db.SaveChangesAsync();
    }

    public async Task DeleteDraftAsync(EmployerProfile employer, int jobId)
    {
        var job = await _db.Jobs.Include(j => j.Applications)
            .FirstOrDefaultAsync(j => j.Id == jobId && j.EmployerProfileId == employer.Id)
            ?? throw new InvalidOperationException("Job not found.");

        if (job.Status != JobStatus.Draft || job.Applications.Count > 0)
        {
            throw new InvalidOperationException("Only draft jobs without applications can be deleted. Close the listing instead.");
        }

        _db.Jobs.Remove(job);
        await _db.SaveChangesAsync();
    }

    public async Task NotifyClosingSoonAsync()
    {
        var soon = DateTime.UtcNow.AddHours(48);
        var jobs = await _db.Jobs
            .Include(j => j.EmployerProfile)
            .Where(j => j.Status == JobStatus.Published && j.ApplicationDeadlineUtc <= soon && j.ApplicationDeadlineUtc > DateTime.UtcNow)
            .ToListAsync();

        foreach (var job in jobs)
        {
            var already = await _db.Notifications.AnyAsync(n =>
                n.UserId == job.EmployerProfile.UserId &&
                n.Type == NotificationType.JobClosingSoon &&
                n.LinkUrl == $"/Employer/EditJob/{job.Id}");
            if (!already)
            {
                await _notifications.NotifyAsync(
                    job.EmployerProfile.UserId,
                    "Job closing soon",
                    $"{job.Title} stops accepting applications within 48 hours.",
                    NotificationType.JobClosingSoon,
                    $"/Employer/EditJob/{job.Id}");
            }
        }
    }

    public static JobEditViewModel ToEditModel(Job job, IReadOnlyList<JobCategory> categories, IReadOnlyList<Skill> skills, bool enableMinimumAge)
    {
        return new JobEditViewModel
        {
            Id = job.Id,
            Title = job.Title,
            Description = job.Description,
            Responsibilities = job.Responsibilities,
            EligibilityRequirements = job.EligibilityRequirements,
            JobCategoryId = job.JobCategoryId,
            Vacancies = job.Vacancies,
            Location = job.Location,
            Address = job.Address,
            WorkStartDate = job.WorkStartDate,
            WorkEndDate = job.WorkEndDate,
            ShiftStartTime = job.ShiftStartTime,
            ShiftEndTime = job.ShiftEndTime,
            PatternWeekday = job.WorkPattern.HasFlag(WorkPattern.Weekday),
            PatternWeekend = job.WorkPattern.HasFlag(WorkPattern.Weekend),
            PatternEvening = job.WorkPattern.HasFlag(WorkPattern.Evening),
            PatternOvernight = job.WorkPattern.HasFlag(WorkPattern.Overnight),
            PatternFestival = job.WorkPattern.HasFlag(WorkPattern.Festival),
            PatternEvent = job.WorkPattern.HasFlag(WorkPattern.Event),
            PatternFlexible = job.WorkPattern.HasFlag(WorkPattern.Flexible),
            PatternSeasonal = job.WorkPattern.HasFlag(WorkPattern.Seasonal),
            PatternHoliday = job.WorkPattern.HasFlag(WorkPattern.Holiday),
            PatternSale = job.WorkPattern.HasFlag(WorkPattern.Sale),
            DemandReason = job.DemandReason,
            PayType = job.PayType,
            PayAmount = job.PayAmount,
            Currency = job.Currency,
            ExperienceLevel = job.ExperienceLevel,
            MinimumAge = job.MinimumAge,
            ApplicationDeadline = job.ApplicationDeadlineUtc.ToLocalTime(),
            SelectedSkillIds = job.RequiredSkills.Select(s => s.SkillId).ToList(),
            Status = job.Status,
            Categories = categories,
            Skills = skills,
            EnableMinimumAge = enableMinimumAge
        };
    }

    private static WorkPattern BuildPattern(JobEditViewModel model)
    {
        var pattern = WorkPattern.None;
        if (model.PatternWeekday) pattern |= WorkPattern.Weekday;
        if (model.PatternWeekend) pattern |= WorkPattern.Weekend;
        if (model.PatternEvening) pattern |= WorkPattern.Evening;
        if (model.PatternOvernight) pattern |= WorkPattern.Overnight;
        if (model.PatternFestival) pattern |= WorkPattern.Festival;
        if (model.PatternEvent) pattern |= WorkPattern.Event;
        if (model.PatternFlexible) pattern |= WorkPattern.Flexible;
        if (model.PatternSeasonal) pattern |= WorkPattern.Seasonal;
        if (model.PatternHoliday) pattern |= WorkPattern.Holiday;
        if (model.PatternSale) pattern |= WorkPattern.Sale;
        return pattern;
    }

    private static bool DateRangeContainsDay(DateOnly start, DateOnly end, DayOfWeek day)
    {
        for (var date = start; date <= end && date <= start.AddDays(31); date = date.AddDays(1))
        {
            if (date.DayOfWeek == day)
            {
                return true;
            }
        }

        return false;
    }
}
