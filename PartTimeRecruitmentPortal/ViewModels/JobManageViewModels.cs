using System.ComponentModel.DataAnnotations;
using PartTimeRecruitmentPortal.Models;

namespace PartTimeRecruitmentPortal.ViewModels;

public class JobEditViewModel
{
    public int Id { get; set; }

    [Required, StringLength(160)]
    public string Title { get; set; } = string.Empty;

    [Required, StringLength(4000)]
    public string Description { get; set; } = string.Empty;

    [StringLength(2000)]
    public string? Responsibilities { get; set; }

    [StringLength(1000)]
    public string? EligibilityRequirements { get; set; }

    [Required]
    public int JobCategoryId { get; set; }

    [Range(1, 500)]
    public int Vacancies { get; set; } = 1;

    [Required, StringLength(120)]
    public string Location { get; set; } = string.Empty;

    [StringLength(250)]
    public string? Address { get; set; }

    [Required, DataType(DataType.Date)]
    public DateOnly WorkStartDate { get; set; } = DateOnly.FromDateTime(DateTime.Today.AddDays(1));

    [Required, DataType(DataType.Date)]
    public DateOnly WorkEndDate { get; set; } = DateOnly.FromDateTime(DateTime.Today.AddDays(1));

    [Required, DataType(DataType.Time)]
    public TimeOnly ShiftStartTime { get; set; } = new(18, 0);

    [Required, DataType(DataType.Time)]
    public TimeOnly ShiftEndTime { get; set; } = new(22, 0);

    public bool PatternWeekday { get; set; }
    public bool PatternWeekend { get; set; }
    public bool PatternEvening { get; set; }
    public bool PatternOvernight { get; set; }
    public bool PatternFestival { get; set; }
    public bool PatternEvent { get; set; }
    public bool PatternFlexible { get; set; }
    public bool PatternSeasonal { get; set; }
    public bool PatternHoliday { get; set; }
    public bool PatternSale { get; set; }

    public DemandReason DemandReason { get; set; } = DemandReason.General;
    public PayType PayType { get; set; } = PayType.Hourly;

    [Range(0, 100000)]
    public decimal PayAmount { get; set; }

    [StringLength(8)]
    public string Currency { get; set; } = "INR";

    public ExperienceLevel ExperienceLevel { get; set; } = ExperienceLevel.Any;
    public int? MinimumAge { get; set; }

    [Required]
    public DateTime ApplicationDeadline { get; set; } = DateTime.Now.AddDays(3);

    public List<int> SelectedSkillIds { get; set; } = [];
    public JobStatus Status { get; set; } = JobStatus.Draft;

    public IReadOnlyList<JobCategory> Categories { get; set; } = [];
    public IReadOnlyList<Skill> Skills { get; set; } = [];
    public bool EnableMinimumAge { get; set; }
}

public class ApplicantListItemViewModel
{
    public int ApplicationId { get; set; }
    public int JobSeekerProfileId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string? Location { get; set; }
    public string? Bio { get; set; }
    public ApplicationStatus Status { get; set; }
    public DateTime AppliedAtUtc { get; set; }
    public IReadOnlyList<string> Skills { get; set; } = [];
    public MatchResultViewModel? Match { get; set; }
}

public class ApplicationHistoryItemViewModel
{
    public int ApplicationId { get; set; }
    public int JobId { get; set; }
    public string JobTitle { get; set; } = string.Empty;
    public string BusinessName { get; set; } = string.Empty;
    public ApplicationStatus Status { get; set; }
    public DateTime AppliedAtUtc { get; set; }
    public DateTime UpdatedAtUtc { get; set; }
    public bool CanWithdraw { get; set; }
    public IReadOnlyList<ApplicationStatusHistory> History { get; set; } = [];
}

public class ReportInputViewModel
{
    public ReportTargetType TargetType { get; set; }
    public int TargetId { get; set; }

    [Required, StringLength(160)]
    public string Reason { get; set; } = string.Empty;

    [StringLength(1500)]
    public string? Details { get; set; }
}
