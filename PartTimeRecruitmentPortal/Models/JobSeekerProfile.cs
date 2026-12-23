using System.ComponentModel.DataAnnotations;

namespace PartTimeRecruitmentPortal.Models;

public class JobSeekerProfile
{
    public int Id { get; set; }

    [Required]
    public string UserId { get; set; } = string.Empty;
    public ApplicationUser User { get; set; } = null!;

    [Required, StringLength(120)]
    public string FullName { get; set; } = string.Empty;

    [Phone, StringLength(30)]
    public string? Phone { get; set; }

    [StringLength(260)]
    public string? PhotoPath { get; set; }

    [StringLength(120)]
    public string? Location { get; set; }

    [StringLength(1000)]
    public string? Bio { get; set; }

    [DataType(DataType.Date)]
    public DateOnly? DateOfBirth { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;

    public ICollection<JobSeekerSkill> Skills { get; set; } = new List<JobSeekerSkill>();
    public ICollection<Education> Education { get; set; } = new List<Education>();
    public ICollection<WorkExperience> Experience { get; set; } = new List<WorkExperience>();
    public ICollection<Availability> Availabilities { get; set; } = new List<Availability>();
    public ICollection<PreferredLocation> PreferredLocations { get; set; } = new List<PreferredLocation>();
    public ICollection<JobSeekerPreferredCategory> PreferredCategories { get; set; } = new List<JobSeekerPreferredCategory>();
    public ICollection<JobApplication> Applications { get; set; } = new List<JobApplication>();
    public ICollection<SavedJob> SavedJobs { get; set; } = new List<SavedJob>();
}
