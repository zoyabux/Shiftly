using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PartTimeRecruitmentPortal.Models;

public class Job
{
    public int Id { get; set; }

    public int EmployerProfileId { get; set; }
    public EmployerProfile EmployerProfile { get; set; } = null!;

    public int JobCategoryId { get; set; }
    public JobCategory JobCategory { get; set; } = null!;

    [Required, StringLength(160)]
    public string Title { get; set; } = string.Empty;

    [Required, StringLength(4000)]
    public string Description { get; set; } = string.Empty;

    [StringLength(2000)]
    public string? Responsibilities { get; set; }

    [StringLength(1000)]
    public string? EligibilityRequirements { get; set; }

    [Range(1, 500)]
    public int Vacancies { get; set; } = 1;

    public int FilledCount { get; set; }

    [Required, StringLength(120)]
    public string Location { get; set; } = string.Empty;

    [StringLength(250)]
    public string? Address { get; set; }

    public DateOnly WorkStartDate { get; set; }
    public DateOnly WorkEndDate { get; set; }
    public TimeOnly ShiftStartTime { get; set; }
    public TimeOnly ShiftEndTime { get; set; }

    public WorkPattern WorkPattern { get; set; }
    public DemandReason DemandReason { get; set; } = DemandReason.General;

    public PayType PayType { get; set; } = PayType.Hourly;

    [Column(TypeName = "decimal(10,2)")]
    [Range(0, 100000)]
    public decimal PayAmount { get; set; }

    [StringLength(8)]
    public string Currency { get; set; } = "INR";

    public ExperienceLevel ExperienceLevel { get; set; } = ExperienceLevel.Any;

    [Range(14, 70)]
    public int? MinimumAge { get; set; }

    public DateTime ApplicationDeadlineUtc { get; set; }
    public JobStatus Status { get; set; } = JobStatus.Draft;
    public string? ModerationNote { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime? PublishedAtUtc { get; set; }

    public ICollection<JobSkill> RequiredSkills { get; set; } = new List<JobSkill>();
    public ICollection<JobApplication> Applications { get; set; } = new List<JobApplication>();
    public ICollection<SavedJob> SavedBy { get; set; } = new List<SavedJob>();

    [NotMapped]
    public bool IsOvernightShift => ShiftEndTime <= ShiftStartTime;
}
