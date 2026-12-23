using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;
using PartTimeRecruitmentPortal.Models;

namespace PartTimeRecruitmentPortal.ViewModels;

public class JobSeekerProfileViewModel
{
    public int Id { get; set; }

    [Required, StringLength(120)]
    public string FullName { get; set; } = string.Empty;

    [Phone]
    public string? Phone { get; set; }

    [StringLength(120)]
    public string? Location { get; set; }

    [StringLength(1000)]
    public string? Bio { get; set; }

    [DataType(DataType.Date)]
    public DateOnly? DateOfBirth { get; set; }

    public string? ExistingPhotoPath { get; set; }
    public IFormFile? Photo { get; set; }

    public List<int> SelectedSkillIds { get; set; } = [];
    public List<int> SelectedCategoryIds { get; set; } = [];
    public string? PreferredLocationsText { get; set; }

    public IReadOnlyList<Skill> AvailableSkills { get; set; } = [];
    public IReadOnlyList<JobCategory> AvailableCategories { get; set; } = [];
    public IReadOnlyList<Education> Education { get; set; } = [];
    public IReadOnlyList<WorkExperience> Experience { get; set; } = [];
    public IReadOnlyList<Availability> Availabilities { get; set; } = [];
    public int CompletionPercent { get; set; }
}

public class EducationInputViewModel
{
    public int? Id { get; set; }

    [Required, StringLength(160)]
    public string Institution { get; set; } = string.Empty;

    [Required, StringLength(120)]
    public string Qualification { get; set; } = string.Empty;

    [StringLength(120)]
    public string? FieldOfStudy { get; set; }

    public int? StartYear { get; set; }
    public int? EndYear { get; set; }
}

public class ExperienceInputViewModel
{
    public int? Id { get; set; }

    [Required, StringLength(120)]
    public string JobTitle { get; set; } = string.Empty;

    [Required, StringLength(160)]
    public string Company { get; set; } = string.Empty;

    [StringLength(800)]
    public string? Description { get; set; }

    [DataType(DataType.Date)]
    public DateOnly? StartDate { get; set; }

    [DataType(DataType.Date)]
    public DateOnly? EndDate { get; set; }

    public bool IsCurrent { get; set; }
}

public class AvailabilityInputViewModel
{
    public int? Id { get; set; }
    public DayOfWeek DayOfWeek { get; set; }

    [DataType(DataType.Time)]
    public TimeOnly StartTime { get; set; } = new(9, 0);

    [DataType(DataType.Time)]
    public TimeOnly EndTime { get; set; } = new(17, 0);
}

public class EmployerProfileViewModel
{
    public int Id { get; set; }

    [Required, StringLength(160)]
    public string BusinessName { get; set; } = string.Empty;

    public int? BusinessCategoryId { get; set; }

    [StringLength(2000)]
    public string? Description { get; set; }

    [StringLength(250)]
    public string? Address { get; set; }

    [StringLength(120)]
    public string? Location { get; set; }

    [StringLength(120)]
    public string? ContactPerson { get; set; }

    [EmailAddress]
    public string? ContactEmail { get; set; }

    [Phone]
    public string? Phone { get; set; }

    [Url]
    public string? Website { get; set; }

    [Url]
    public string? SocialLink { get; set; }

    public EmployerApprovalStatus ApprovalStatus { get; set; }
    public string? ModerationNote { get; set; }
    public IReadOnlyList<JobCategory> Categories { get; set; } = [];
}
