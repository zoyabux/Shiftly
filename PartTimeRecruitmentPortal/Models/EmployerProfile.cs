using System.ComponentModel.DataAnnotations;

namespace PartTimeRecruitmentPortal.Models;

public class EmployerProfile
{
    public int Id { get; set; }

    [Required]
    public string UserId { get; set; } = string.Empty;
    public ApplicationUser User { get; set; } = null!;

    [Required, StringLength(160)]
    public string BusinessName { get; set; } = string.Empty;

    public int? BusinessCategoryId { get; set; }
    public JobCategory? BusinessCategory { get; set; }

    [StringLength(2000)]
    public string? Description { get; set; }

    [StringLength(250)]
    public string? Address { get; set; }

    [StringLength(120)]
    public string? Location { get; set; }

    [StringLength(120)]
    public string? ContactPerson { get; set; }

    [EmailAddress, StringLength(160)]
    public string? ContactEmail { get; set; }

    [Phone, StringLength(30)]
    public string? Phone { get; set; }

    [Url, StringLength(250)]
    public string? Website { get; set; }

    [Url, StringLength(250)]
    public string? SocialLink { get; set; }

    public EmployerApprovalStatus ApprovalStatus { get; set; } = EmployerApprovalStatus.Pending;
    public string? ModerationNote { get; set; }
    public DateTime? ReviewedAtUtc { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;

    public ICollection<Job> Jobs { get; set; } = new List<Job>();
}
