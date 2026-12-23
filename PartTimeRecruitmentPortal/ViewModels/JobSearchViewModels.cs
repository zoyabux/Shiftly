using PartTimeRecruitmentPortal.Models;

namespace PartTimeRecruitmentPortal.ViewModels;

public class JobSearchViewModel
{
    public string? Keyword { get; set; }
    public int? SkillId { get; set; }
    public string? Location { get; set; }
    public int? CategoryId { get; set; }
    public DateOnly? Date { get; set; }
    public DayOfWeek? DayOfWeek { get; set; }
    public ShiftPeriod Shift { get; set; } = ShiftPeriod.Any;
    public decimal? MinPay { get; set; }
    public decimal? MaxPay { get; set; }
    public WorkPattern? JobType { get; set; }
    public DemandReason? DemandReason { get; set; }
    public string Sort { get; set; } = "newest";
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 9;
    public int TotalCount { get; set; }
    public int TotalPages => PageSize == 0 ? 0 : (int)Math.Ceiling(TotalCount / (double)PageSize);

    public IReadOnlyList<JobCardViewModel> Jobs { get; set; } = [];
    public IReadOnlyList<JobCategory> Categories { get; set; } = [];
    public IReadOnlyList<Skill> Skills { get; set; } = [];
}

public class JobCardViewModel
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string BusinessName { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
    public string CategoryName { get; set; } = string.Empty;
    public DateOnly WorkStartDate { get; set; }
    public DateOnly WorkEndDate { get; set; }
    public TimeOnly ShiftStartTime { get; set; }
    public TimeOnly ShiftEndTime { get; set; }
    public PayType PayType { get; set; }
    public decimal PayAmount { get; set; }
    public string Currency { get; set; } = "INR";
    public DateTime ApplicationDeadlineUtc { get; set; }
    public WorkPattern WorkPattern { get; set; }
    public DemandReason DemandReason { get; set; }
    public IReadOnlyList<string> Skills { get; set; } = [];
    public bool IsSaved { get; set; }
    public MatchResultViewModel? Match { get; set; }
}

public class JobDetailsViewModel
{
    public Job Job { get; set; } = null!;
    public bool IsSaved { get; set; }
    public bool HasApplied { get; set; }
    public bool CanApply { get; set; }
    public string? ApplyBlockReason { get; set; }
    public MatchResultViewModel? Match { get; set; }
    public bool IsOwner { get; set; }
}

public class MatchResultViewModel
{
    public int Score { get; set; }
    public string Label { get; set; } = "Low match";
    public IReadOnlyList<string> Factors { get; set; } = [];
    public IReadOnlyList<string> MatchedSkills { get; set; } = [];
    public IReadOnlyList<string> MissingSkills { get; set; } = [];
}

public class ApplyJobViewModel
{
    public int JobId { get; set; }
    public string JobTitle { get; set; } = string.Empty;
    public string? CoverNote { get; set; }
}

public class PagedResult<T>
{
    public IReadOnlyList<T> Items { get; set; } = [];
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalCount { get; set; }
}
