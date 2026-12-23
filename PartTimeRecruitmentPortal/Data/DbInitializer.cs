using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using PartTimeRecruitmentPortal.Helpers;
using PartTimeRecruitmentPortal.Models;

namespace PartTimeRecruitmentPortal.Data;

public static class DbInitializer
{
    public static async Task InitializeAsync(IServiceProvider services, IHostEnvironment environment, IConfiguration configuration)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger("DbInitializer");

        await db.Database.MigrateAsync();
        await SeedRolesAsync(roleManager);
        await SeedCatalogAsync(db);

        if (environment.IsDevelopment() && configuration.GetValue("Seed:EnableDemoData", false))
        {
            await SeedDevelopmentDataAsync(db, userManager, configuration, logger);
        }
        else
        {
            await EnsureAdminFromConfigurationAsync(userManager, configuration, logger);
        }
    }

    private static async Task SeedRolesAsync(RoleManager<IdentityRole> roleManager)
    {
        foreach (var role in new[] { AppRoles.JobSeeker, AppRoles.Employer, AppRoles.Admin })
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole(role));
            }
        }
    }

    private static async Task SeedCatalogAsync(ApplicationDbContext db)
    {
        if (!await db.JobCategories.AnyAsync())
        {
            db.JobCategories.AddRange(
                new JobCategory { Name = "Retail", Description = "Shops, malls, and store support" },
                new JobCategory { Name = "Supermarket", Description = "Grocery and supermarket shifts" },
                new JobCategory { Name = "Hospitality", Description = "Restaurants, cafés, and food outlets" },
                new JobCategory { Name = "Events", Description = "Venues, promotions, and event staffing" },
                new JobCategory { Name = "Warehouse", Description = "Packing, sorting, and logistics support" },
                new JobCategory { Name = "Customer Service", Description = "Front desk, cashier, and guest support" }
            );
        }

        if (!await db.SkillCategories.AnyAsync())
        {
            var customer = new SkillCategory { Name = "Customer facing" };
            var operations = new SkillCategory { Name = "Operations" };
            var food = new SkillCategory { Name = "Food service" };
            db.SkillCategories.AddRange(customer, operations, food);
            await db.SaveChangesAsync();

            db.Skills.AddRange(
                new Skill { Name = "Cash handling", SkillCategoryId = customer.Id },
                new Skill { Name = "Customer service", SkillCategoryId = customer.Id },
                new Skill { Name = "Sales support", SkillCategoryId = customer.Id },
                new Skill { Name = "Stock replenishment", SkillCategoryId = operations.Id },
                new Skill { Name = "Inventory counting", SkillCategoryId = operations.Id },
                new Skill { Name = "Packing", SkillCategoryId = operations.Id },
                new Skill { Name = "Food handling", SkillCategoryId = food.Id },
                new Skill { Name = "Barista basics", SkillCategoryId = food.Id },
                new Skill { Name = "Table service", SkillCategoryId = food.Id },
                new Skill { Name = "Event setup", SkillCategoryId = operations.Id }
            );
        }

        await db.SaveChangesAsync();
    }

    private static async Task EnsureAdminFromConfigurationAsync(UserManager<ApplicationUser> userManager, IConfiguration configuration, ILogger logger)
    {
        var email = configuration["Seed:AdminEmail"];
        var password = configuration["Seed:AdminPassword"];
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
        {
            logger.LogInformation("No production admin credentials were configured. Create an admin account through a secure setup process.");
            return;
        }

        await EnsureUserAsync(userManager, email, password, "Platform Admin", AccountType.Admin, AppRoles.Admin);
    }

    private static async Task SeedDevelopmentDataAsync(
        ApplicationDbContext db,
        UserManager<ApplicationUser> userManager,
        IConfiguration configuration,
        ILogger logger)
    {
        var adminEmail = configuration["Seed:AdminEmail"] ?? "admin@shiftly.local";
        var adminPassword = configuration["Seed:AdminPassword"] ?? "ShiftlyAdmin!234";
        var seekerEmail = configuration["Seed:DemoSeekerEmail"] ?? "seeker@shiftly.local";
        var employerEmail = configuration["Seed:DemoEmployerEmail"] ?? "employer@shiftly.local";
        var demoPassword = configuration["Seed:DemoPassword"] ?? "ShiftlyDemo!234";

        await EnsureUserAsync(userManager, adminEmail, adminPassword, "Platform Admin", AccountType.Admin, AppRoles.Admin);
        var seeker = await EnsureUserAsync(userManager, seekerEmail, demoPassword, "Asha Raman", AccountType.JobSeeker, AppRoles.JobSeeker);
        var employerUser = await EnsureUserAsync(userManager, employerEmail, demoPassword, "Rohan Mehta", AccountType.Employer, AppRoles.Employer);

        var retail = await db.JobCategories.FirstAsync(c => c.Name == "Retail");
        var hospitality = await db.JobCategories.FirstAsync(c => c.Name == "Hospitality");
        var customerSkill = await db.Skills.FirstAsync(s => s.Name == "Customer service");
        var cashSkill = await db.Skills.FirstAsync(s => s.Name == "Cash handling");
        var foodSkill = await db.Skills.FirstAsync(s => s.Name == "Food handling");

        var seekerProfile = await db.JobSeekerProfiles.FirstOrDefaultAsync(p => p.UserId == seeker.Id);
        if (seekerProfile is null)
        {
            seekerProfile = new JobSeekerProfile
            {
                UserId = seeker.Id,
                FullName = seeker.FullName,
                Phone = "9876543210",
                Location = "Bengaluru",
                Bio = "College student looking for evening and weekend retail shifts.",
                DateOfBirth = new DateOnly(2003, 4, 12)
            };
            db.JobSeekerProfiles.Add(seekerProfile);
            await db.SaveChangesAsync();

            db.JobSeekerSkills.AddRange(
                new JobSeekerSkill { JobSeekerProfileId = seekerProfile.Id, SkillId = customerSkill.Id },
                new JobSeekerSkill { JobSeekerProfileId = seekerProfile.Id, SkillId = cashSkill.Id });
            db.JobSeekerPreferredCategories.Add(new JobSeekerPreferredCategory { JobSeekerProfileId = seekerProfile.Id, JobCategoryId = retail.Id });
            db.PreferredLocations.Add(new PreferredLocation { JobSeekerProfileId = seekerProfile.Id, LocationName = "Bengaluru" });
            db.Availabilities.AddRange(
                new Availability { JobSeekerProfileId = seekerProfile.Id, DayOfWeek = DayOfWeek.Friday, StartTime = new TimeOnly(17, 0), EndTime = new TimeOnly(22, 0) },
                new Availability { JobSeekerProfileId = seekerProfile.Id, DayOfWeek = DayOfWeek.Saturday, StartTime = new TimeOnly(10, 0), EndTime = new TimeOnly(20, 0) },
                new Availability { JobSeekerProfileId = seekerProfile.Id, DayOfWeek = DayOfWeek.Sunday, StartTime = new TimeOnly(10, 0), EndTime = new TimeOnly(18, 0) });
            db.Educations.Add(new Education
            {
                JobSeekerProfileId = seekerProfile.Id,
                Institution = "City College",
                Qualification = "B.Com",
                FieldOfStudy = "Commerce",
                StartYear = 2022,
                EndYear = 2025
            });
        }

        var employer = await db.EmployerProfiles.FirstOrDefaultAsync(p => p.UserId == employerUser.Id);
        if (employer is null)
        {
            employer = new EmployerProfile
            {
                UserId = employerUser.Id,
                BusinessName = "GreenBasket Market",
                BusinessCategoryId = retail.Id,
                Description = "Neighbourhood supermarket that needs extra staff on weekends and festival evenings.",
                Address = "12 Market Road",
                Location = "Bengaluru",
                ContactPerson = "Rohan Mehta",
                ContactEmail = employerEmail,
                Phone = "9988776655",
                ApprovalStatus = EmployerApprovalStatus.Approved,
                ReviewedAtUtc = DateTime.UtcNow
            };
            db.EmployerProfiles.Add(employer);
            await db.SaveChangesAsync();
        }

        if (!await db.Jobs.AnyAsync())
        {
            var weekendJob = new Job
            {
                EmployerProfileId = employer.Id,
                JobCategoryId = retail.Id,
                Title = "Weekend cashier support",
                Description = "Help customers at checkout during busy weekend hours.",
                Responsibilities = "Scan items, handle payments, and keep the counter tidy.",
                Vacancies = 3,
                Location = "Bengaluru",
                Address = "12 Market Road",
                WorkStartDate = DateOnly.FromDateTime(DateTime.Today.AddDays(2)),
                WorkEndDate = DateOnly.FromDateTime(DateTime.Today.AddDays(16)),
                ShiftStartTime = new TimeOnly(16, 0),
                ShiftEndTime = new TimeOnly(21, 0),
                WorkPattern = WorkPattern.Weekend | WorkPattern.Evening,
                DemandReason = DemandReason.WeekendRush,
                PayType = PayType.Hourly,
                PayAmount = 180,
                Currency = "INR",
                ExperienceLevel = ExperienceLevel.Entry,
                MinimumAge = 18,
                ApplicationDeadlineUtc = DateTime.UtcNow.AddDays(10),
                Status = JobStatus.Published,
                PublishedAtUtc = DateTime.UtcNow
            };

            var cafeJob = new Job
            {
                EmployerProfileId = employer.Id,
                JobCategoryId = hospitality.Id,
                Title = "Festival evening cafe helper",
                Description = "Support a busy cafe counter during the festival shopping week.",
                Responsibilities = "Prepare simple orders, restock cups, and guide the queue.",
                Vacancies = 2,
                Location = "Bengaluru",
                WorkStartDate = DateOnly.FromDateTime(DateTime.Today.AddDays(5)),
                WorkEndDate = DateOnly.FromDateTime(DateTime.Today.AddDays(12)),
                ShiftStartTime = new TimeOnly(18, 0),
                ShiftEndTime = new TimeOnly(22, 0),
                WorkPattern = WorkPattern.Evening | WorkPattern.Festival | WorkPattern.Seasonal,
                DemandReason = DemandReason.FestivalSeason,
                PayType = PayType.Daily,
                PayAmount = 900,
                Currency = "INR",
                ExperienceLevel = ExperienceLevel.Any,
                ApplicationDeadlineUtc = DateTime.UtcNow.AddDays(8),
                Status = JobStatus.Published,
                PublishedAtUtc = DateTime.UtcNow
            };

            db.Jobs.AddRange(weekendJob, cafeJob);
            await db.SaveChangesAsync();
            db.JobSkills.AddRange(
                new JobSkill { JobId = weekendJob.Id, SkillId = cashSkill.Id },
                new JobSkill { JobId = weekendJob.Id, SkillId = customerSkill.Id },
                new JobSkill { JobId = cafeJob.Id, SkillId = foodSkill.Id },
                new JobSkill { JobId = cafeJob.Id, SkillId = customerSkill.Id });
            await db.SaveChangesAsync();
        }

        logger.LogWarning("Development demo accounts are enabled. Do not use these credentials in production.");
    }

    private static async Task<ApplicationUser> EnsureUserAsync(
        UserManager<ApplicationUser> userManager,
        string email,
        string password,
        string fullName,
        AccountType accountType,
        string role)
    {
        var user = await userManager.FindByEmailAsync(email);
        if (user is not null)
        {
            return user;
        }

        user = new ApplicationUser
        {
            UserName = email,
            Email = email,
            EmailConfirmed = true,
            FullName = fullName,
            AccountType = accountType,
            IsActive = true
        };

        var result = await userManager.CreateAsync(user, password);
        if (!result.Succeeded)
        {
            throw new InvalidOperationException(string.Join("; ", result.Errors.Select(e => e.Description)));
        }

        await userManager.AddToRoleAsync(user, role);
        return user;
    }
}
