using System.ComponentModel.DataAnnotations;

namespace PartTimeRecruitmentPortal.Models;

public class JobCategory
{
    public int Id { get; set; }

    [Required, StringLength(80)]
    public string Name { get; set; } = string.Empty;

    [StringLength(250)]
    public string? Description { get; set; }

    public bool IsActive { get; set; } = true;

    public ICollection<Job> Jobs { get; set; } = new List<Job>();
    public ICollection<EmployerProfile> Employers { get; set; } = new List<EmployerProfile>();
    public ICollection<JobSeekerPreferredCategory> PreferredBySeekers { get; set; } = new List<JobSeekerPreferredCategory>();
}

public class SkillCategory
{
    public int Id { get; set; }

    [Required, StringLength(80)]
    public string Name { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;

    public ICollection<Skill> Skills { get; set; } = new List<Skill>();
}

public class Skill
{
    public int Id { get; set; }

    [Required, StringLength(80)]
    public string Name { get; set; } = string.Empty;

    public int SkillCategoryId { get; set; }
    public SkillCategory SkillCategory { get; set; } = null!;

    public bool IsActive { get; set; } = true;

    public ICollection<JobSeekerSkill> JobSeekers { get; set; } = new List<JobSeekerSkill>();
    public ICollection<JobSkill> Jobs { get; set; } = new List<JobSkill>();
}

public class JobSeekerSkill
{
    public int JobSeekerProfileId { get; set; }
    public JobSeekerProfile JobSeekerProfile { get; set; } = null!;

    public int SkillId { get; set; }
    public Skill Skill { get; set; } = null!;
}

public class JobSkill
{
    public int JobId { get; set; }
    public Job Job { get; set; } = null!;

    public int SkillId { get; set; }
    public Skill Skill { get; set; } = null!;
}

public class JobSeekerPreferredCategory
{
    public int JobSeekerProfileId { get; set; }
    public JobSeekerProfile JobSeekerProfile { get; set; } = null!;

    public int JobCategoryId { get; set; }
    public JobCategory JobCategory { get; set; } = null!;
}

public class PreferredLocation
{
    public int Id { get; set; }
    public int JobSeekerProfileId { get; set; }
    public JobSeekerProfile JobSeekerProfile { get; set; } = null!;

    [Required, StringLength(120)]
    public string LocationName { get; set; } = string.Empty;
}

public class Education
{
    public int Id { get; set; }
    public int JobSeekerProfileId { get; set; }
    public JobSeekerProfile JobSeekerProfile { get; set; } = null!;

    [Required, StringLength(160)]
    public string Institution { get; set; } = string.Empty;

    [Required, StringLength(120)]
    public string Qualification { get; set; } = string.Empty;

    [StringLength(120)]
    public string? FieldOfStudy { get; set; }

    public int? StartYear { get; set; }
    public int? EndYear { get; set; }
}

public class WorkExperience
{
    public int Id { get; set; }
    public int JobSeekerProfileId { get; set; }
    public JobSeekerProfile JobSeekerProfile { get; set; } = null!;

    [Required, StringLength(120)]
    public string JobTitle { get; set; } = string.Empty;

    [Required, StringLength(160)]
    public string Company { get; set; } = string.Empty;

    [StringLength(800)]
    public string? Description { get; set; }

    public DateOnly? StartDate { get; set; }
    public DateOnly? EndDate { get; set; }
    public bool IsCurrent { get; set; }
}

public class Availability
{
    public int Id { get; set; }
    public int JobSeekerProfileId { get; set; }
    public JobSeekerProfile JobSeekerProfile { get; set; } = null!;

    public DayOfWeek DayOfWeek { get; set; }
    public TimeOnly StartTime { get; set; }
    public TimeOnly EndTime { get; set; }
}
