using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using PartTimeRecruitmentPortal.Models;

namespace PartTimeRecruitmentPortal.Data;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<JobSeekerProfile> JobSeekerProfiles => Set<JobSeekerProfile>();
    public DbSet<EmployerProfile> EmployerProfiles => Set<EmployerProfile>();
    public DbSet<JobCategory> JobCategories => Set<JobCategory>();
    public DbSet<SkillCategory> SkillCategories => Set<SkillCategory>();
    public DbSet<Skill> Skills => Set<Skill>();
    public DbSet<JobSeekerSkill> JobSeekerSkills => Set<JobSeekerSkill>();
    public DbSet<Job> Jobs => Set<Job>();
    public DbSet<JobSkill> JobSkills => Set<JobSkill>();
    public DbSet<JobApplication> JobApplications => Set<JobApplication>();
    public DbSet<ApplicationStatusHistory> ApplicationStatusHistories => Set<ApplicationStatusHistory>();
    public DbSet<Availability> Availabilities => Set<Availability>();
    public DbSet<SavedJob> SavedJobs => Set<SavedJob>();
    public DbSet<Notification> Notifications => Set<Notification>();
    public DbSet<Report> Reports => Set<Report>();
    public DbSet<Education> Educations => Set<Education>();
    public DbSet<WorkExperience> WorkExperiences => Set<WorkExperience>();
    public DbSet<PreferredLocation> PreferredLocations => Set<PreferredLocation>();
    public DbSet<JobSeekerPreferredCategory> JobSeekerPreferredCategories => Set<JobSeekerPreferredCategory>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<ApplicationUser>(entity =>
        {
            entity.Property(x => x.FullName).HasMaxLength(120).IsRequired();
            entity.HasIndex(x => x.AccountType);
        });

        builder.Entity<JobSeekerProfile>(entity =>
        {
            entity.HasIndex(x => x.UserId).IsUnique();
            entity.HasOne(x => x.User)
                .WithOne(x => x.JobSeekerProfile)
                .HasForeignKey<JobSeekerProfile>(x => x.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<EmployerProfile>(entity =>
        {
            entity.HasIndex(x => x.UserId).IsUnique();
            entity.HasIndex(x => x.ApprovalStatus);
            entity.HasOne(x => x.User)
                .WithOne(x => x.EmployerProfile)
                .HasForeignKey<EmployerProfile>(x => x.UserId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(x => x.BusinessCategory)
                .WithMany(x => x.Employers)
                .HasForeignKey(x => x.BusinessCategoryId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        builder.Entity<JobCategory>(entity =>
        {
            entity.HasIndex(x => x.Name).IsUnique();
        });

        builder.Entity<SkillCategory>(entity =>
        {
            entity.HasIndex(x => x.Name).IsUnique();
        });

        builder.Entity<Skill>(entity =>
        {
            entity.HasIndex(x => new { x.SkillCategoryId, x.Name }).IsUnique();
            entity.HasOne(x => x.SkillCategory)
                .WithMany(x => x.Skills)
                .HasForeignKey(x => x.SkillCategoryId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<JobSeekerSkill>(entity =>
        {
            entity.HasKey(x => new { x.JobSeekerProfileId, x.SkillId });
            entity.HasOne(x => x.JobSeekerProfile)
                .WithMany(x => x.Skills)
                .HasForeignKey(x => x.JobSeekerProfileId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(x => x.Skill)
                .WithMany(x => x.JobSeekers)
                .HasForeignKey(x => x.SkillId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<JobSkill>(entity =>
        {
            entity.HasKey(x => new { x.JobId, x.SkillId });
            entity.HasOne(x => x.Job)
                .WithMany(x => x.RequiredSkills)
                .HasForeignKey(x => x.JobId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(x => x.Skill)
                .WithMany(x => x.Jobs)
                .HasForeignKey(x => x.SkillId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<JobSeekerPreferredCategory>(entity =>
        {
            entity.HasKey(x => new { x.JobSeekerProfileId, x.JobCategoryId });
            entity.HasOne(x => x.JobSeekerProfile)
                .WithMany(x => x.PreferredCategories)
                .HasForeignKey(x => x.JobSeekerProfileId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(x => x.JobCategory)
                .WithMany(x => x.PreferredBySeekers)
                .HasForeignKey(x => x.JobCategoryId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<Job>(entity =>
        {
            entity.HasIndex(x => x.Status);
            entity.HasIndex(x => x.Location);
            entity.HasIndex(x => x.JobCategoryId);
            entity.HasIndex(x => x.ApplicationDeadlineUtc);
            entity.HasIndex(x => x.WorkStartDate);
            entity.HasOne(x => x.EmployerProfile)
                .WithMany(x => x.Jobs)
                .HasForeignKey(x => x.EmployerProfileId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(x => x.JobCategory)
                .WithMany(x => x.Jobs)
                .HasForeignKey(x => x.JobCategoryId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<JobApplication>(entity =>
        {
            entity.HasIndex(x => new { x.JobId, x.JobSeekerProfileId }).IsUnique();
            entity.HasIndex(x => x.Status);
            entity.HasOne(x => x.Job)
                .WithMany(x => x.Applications)
                .HasForeignKey(x => x.JobId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(x => x.JobSeekerProfile)
                .WithMany(x => x.Applications)
                .HasForeignKey(x => x.JobSeekerProfileId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<ApplicationStatusHistory>(entity =>
        {
            entity.HasOne(x => x.JobApplication)
                .WithMany(x => x.StatusHistory)
                .HasForeignKey(x => x.JobApplicationId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(x => x.ChangedByUser)
                .WithMany()
                .HasForeignKey(x => x.ChangedByUserId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        builder.Entity<SavedJob>(entity =>
        {
            entity.HasKey(x => new { x.JobSeekerProfileId, x.JobId });
            entity.HasOne(x => x.JobSeekerProfile)
                .WithMany(x => x.SavedJobs)
                .HasForeignKey(x => x.JobSeekerProfileId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(x => x.Job)
                .WithMany(x => x.SavedBy)
                .HasForeignKey(x => x.JobId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<Notification>(entity =>
        {
            entity.HasIndex(x => new { x.UserId, x.IsRead });
            entity.HasOne(x => x.User)
                .WithMany(x => x.Notifications)
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<Report>(entity =>
        {
            entity.HasIndex(x => x.Status);
            entity.HasOne(x => x.ReporterUser)
                .WithMany(x => x.ReportsFiled)
                .HasForeignKey(x => x.ReporterUserId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<Availability>(entity =>
        {
            entity.HasIndex(x => new { x.JobSeekerProfileId, x.DayOfWeek });
        });
    }
}
