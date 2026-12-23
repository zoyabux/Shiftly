using PartTimeRecruitmentPortal.Models;

namespace PartTimeRecruitmentPortal.ViewModels;

public class JobSeekerDashboardViewModel
{
    public string FullName { get; set; } = string.Empty;
    public int ProfileCompletion { get; set; }
    public IReadOnlyList<JobCardViewModel> RecommendedJobs { get; set; } = [];
    public IReadOnlyList<JobCardViewModel> SavedJobs { get; set; } = [];
    public IReadOnlyList<ApplicationHistoryItemViewModel> RecentApplications { get; set; } = [];
    public IReadOnlyList<JobCardViewModel> UpcomingShifts { get; set; } = [];
    public int UnreadNotifications { get; set; }
}

public class EmployerDashboardViewModel
{
    public string BusinessName { get; set; } = string.Empty;
    public EmployerApprovalStatus ApprovalStatus { get; set; }
    public int ActiveJobs { get; set; }
    public int TotalApplicants { get; set; }
    public int VacanciesFilled { get; set; }
    public int PendingApplications { get; set; }
    public IReadOnlyList<Job> JobsNeedingAttention { get; set; } = [];
    public IReadOnlyList<Job> RecentJobs { get; set; } = [];
}

public class AdminDashboardViewModel
{
    public int TotalUsers { get; set; }
    public int TotalJobSeekers { get; set; }
    public int TotalEmployers { get; set; }
    public int PendingEmployers { get; set; }
    public int ActiveJobs { get; set; }
    public int TotalApplications { get; set; }
    public int OpenReports { get; set; }
    public int SuspendedJobs { get; set; }
}

public class HomeIndexViewModel
{
    public int PublishedJobCount { get; set; }
    public int EmployerCount { get; set; }
    public IReadOnlyList<JobCardViewModel> FeaturedJobs { get; set; } = [];
    public IReadOnlyList<JobCategory> Categories { get; set; } = [];
}
