using System.ComponentModel.DataAnnotations;

namespace PartTimeRecruitmentPortal.Models;

public class JobApplication
{
    public int Id { get; set; }

    public int JobId { get; set; }
    public Job Job { get; set; } = null!;

    public int JobSeekerProfileId { get; set; }
    public JobSeekerProfile JobSeekerProfile { get; set; } = null!;

    [StringLength(1000)]
    public string? CoverNote { get; set; }

    public ApplicationStatus Status { get; set; } = ApplicationStatus.Submitted;
    public DateTime AppliedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;

    public ICollection<ApplicationStatusHistory> StatusHistory { get; set; } = new List<ApplicationStatusHistory>();
}

public class ApplicationStatusHistory
{
    public int Id { get; set; }
    public int JobApplicationId { get; set; }
    public JobApplication JobApplication { get; set; } = null!;

    public ApplicationStatus? FromStatus { get; set; }
    public ApplicationStatus ToStatus { get; set; }

    public string? ChangedByUserId { get; set; }
    public ApplicationUser? ChangedByUser { get; set; }

    [StringLength(400)]
    public string? Note { get; set; }

    public DateTime ChangedAtUtc { get; set; } = DateTime.UtcNow;
}

public class SavedJob
{
    public int JobSeekerProfileId { get; set; }
    public JobSeekerProfile JobSeekerProfile { get; set; } = null!;

    public int JobId { get; set; }
    public Job Job { get; set; } = null!;

    public DateTime SavedAtUtc { get; set; } = DateTime.UtcNow;
}

public class Notification
{
    public int Id { get; set; }

    [Required]
    public string UserId { get; set; } = string.Empty;
    public ApplicationUser User { get; set; } = null!;

    [Required, StringLength(160)]
    public string Title { get; set; } = string.Empty;

    [Required, StringLength(600)]
    public string Message { get; set; } = string.Empty;

    [StringLength(250)]
    public string? LinkUrl { get; set; }

    public NotificationType Type { get; set; } = NotificationType.General;
    public bool IsRead { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}

public class Report
{
    public int Id { get; set; }

    [Required]
    public string ReporterUserId { get; set; } = string.Empty;
    public ApplicationUser ReporterUser { get; set; } = null!;

    public ReportTargetType TargetType { get; set; }
    public int TargetId { get; set; }

    [Required, StringLength(160)]
    public string Reason { get; set; } = string.Empty;

    [StringLength(1500)]
    public string? Details { get; set; }

    public ReportStatus Status { get; set; } = ReportStatus.Open;
    public string? ResolvedByUserId { get; set; }

    [StringLength(800)]
    public string? ResolutionNote { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime? ResolvedAtUtc { get; set; }
}
