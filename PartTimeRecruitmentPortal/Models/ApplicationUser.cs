using Microsoft.AspNetCore.Identity;

namespace PartTimeRecruitmentPortal.Models;

public class ApplicationUser : IdentityUser
{
    public string FullName { get; set; } = string.Empty;
    public AccountType AccountType { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public bool IsActive { get; set; } = true;

    public JobSeekerProfile? JobSeekerProfile { get; set; }
    public EmployerProfile? EmployerProfile { get; set; }
    public ICollection<Notification> Notifications { get; set; } = new List<Notification>();
    public ICollection<Report> ReportsFiled { get; set; } = new List<Report>();
}
