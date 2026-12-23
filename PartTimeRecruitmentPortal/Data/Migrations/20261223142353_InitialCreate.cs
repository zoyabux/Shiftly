using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PartTimeRecruitmentPortal.Data.Migrations;

/// <inheritdoc />
public partial class _20261223142353_InitialCreate : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "AspNetRoles",
            columns: table => new
            {
                Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                Name = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                NormalizedName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AspNetRoles", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "AspNetUsers",
            columns: table => new
            {
                Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                FullName = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                AccountType = table.Column<int>(type: "int", nullable: false),
                CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                IsActive = table.Column<bool>(type: "bit", nullable: false),
                UserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                NormalizedUserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                Email = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                NormalizedEmail = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                EmailConfirmed = table.Column<bool>(type: "bit", nullable: false),
                PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: true),
                SecurityStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                PhoneNumberConfirmed = table.Column<bool>(type: "bit", nullable: false),
                TwoFactorEnabled = table.Column<bool>(type: "bit", nullable: false),
                LockoutEnd = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                LockoutEnabled = table.Column<bool>(type: "bit", nullable: false),
                AccessFailedCount = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AspNetUsers", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "JobCategories",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Name = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                Description = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                IsActive = table.Column<bool>(type: "bit", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_JobCategories", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "SkillCategories",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Name = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                IsActive = table.Column<bool>(type: "bit", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_SkillCategories", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "AspNetRoleClaims",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                RoleId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AspNetRoleClaims", x => x.Id);
                table.ForeignKey(
                    name: "FK_AspNetRoleClaims_AspNetRoles_RoleId",
                    column: x => x.RoleId,
                    principalTable: "AspNetRoles",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "AspNetUserClaims",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AspNetUserClaims", x => x.Id);
                table.ForeignKey(
                    name: "FK_AspNetUserClaims_AspNetUsers_UserId",
                    column: x => x.UserId,
                    principalTable: "AspNetUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "AspNetUserLogins",
            columns: table => new
            {
                LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                ProviderKey = table.Column<string>(type: "nvarchar(450)", nullable: false),
                ProviderDisplayName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                UserId = table.Column<string>(type: "nvarchar(450)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AspNetUserLogins", x => new { x.LoginProvider, x.ProviderKey });
                table.ForeignKey(
                    name: "FK_AspNetUserLogins_AspNetUsers_UserId",
                    column: x => x.UserId,
                    principalTable: "AspNetUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "AspNetUserRoles",
            columns: table => new
            {
                UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                RoleId = table.Column<string>(type: "nvarchar(450)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AspNetUserRoles", x => new { x.UserId, x.RoleId });
                table.ForeignKey(
                    name: "FK_AspNetUserRoles_AspNetRoles_RoleId",
                    column: x => x.RoleId,
                    principalTable: "AspNetRoles",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_AspNetUserRoles_AspNetUsers_UserId",
                    column: x => x.UserId,
                    principalTable: "AspNetUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "AspNetUserTokens",
            columns: table => new
            {
                UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                Name = table.Column<string>(type: "nvarchar(450)", nullable: false),
                Value = table.Column<string>(type: "nvarchar(max)", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AspNetUserTokens", x => new { x.UserId, x.LoginProvider, x.Name });
                table.ForeignKey(
                    name: "FK_AspNetUserTokens_AspNetUsers_UserId",
                    column: x => x.UserId,
                    principalTable: "AspNetUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "JobSeekerProfiles",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                FullName = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                Phone = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                PhotoPath = table.Column<string>(type: "nvarchar(260)", maxLength: 260, nullable: true),
                Location = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: true),
                Bio = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                DateOfBirth = table.Column<DateOnly>(type: "date", nullable: true),
                CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                UpdatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_JobSeekerProfiles", x => x.Id);
                table.ForeignKey(
                    name: "FK_JobSeekerProfiles_AspNetUsers_UserId",
                    column: x => x.UserId,
                    principalTable: "AspNetUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "Notifications",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                Title = table.Column<string>(type: "nvarchar(160)", maxLength: 160, nullable: false),
                Message = table.Column<string>(type: "nvarchar(600)", maxLength: 600, nullable: false),
                LinkUrl = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                Type = table.Column<int>(type: "int", nullable: false),
                IsRead = table.Column<bool>(type: "bit", nullable: false),
                CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Notifications", x => x.Id);
                table.ForeignKey(
                    name: "FK_Notifications_AspNetUsers_UserId",
                    column: x => x.UserId,
                    principalTable: "AspNetUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "Reports",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                ReporterUserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                TargetType = table.Column<int>(type: "int", nullable: false),
                TargetId = table.Column<int>(type: "int", nullable: false),
                Reason = table.Column<string>(type: "nvarchar(160)", maxLength: 160, nullable: false),
                Details = table.Column<string>(type: "nvarchar(1500)", maxLength: 1500, nullable: true),
                Status = table.Column<int>(type: "int", nullable: false),
                ResolvedByUserId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                ResolutionNote = table.Column<string>(type: "nvarchar(800)", maxLength: 800, nullable: true),
                CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                ResolvedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Reports", x => x.Id);
                table.ForeignKey(
                    name: "FK_Reports_AspNetUsers_ReporterUserId",
                    column: x => x.ReporterUserId,
                    principalTable: "AspNetUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "EmployerProfiles",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                BusinessName = table.Column<string>(type: "nvarchar(160)", maxLength: 160, nullable: false),
                BusinessCategoryId = table.Column<int>(type: "int", nullable: true),
                Description = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                Address = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                Location = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: true),
                ContactPerson = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: true),
                ContactEmail = table.Column<string>(type: "nvarchar(160)", maxLength: 160, nullable: true),
                Phone = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                Website = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                SocialLink = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                ApprovalStatus = table.Column<int>(type: "int", nullable: false),
                ModerationNote = table.Column<string>(type: "nvarchar(max)", nullable: true),
                ReviewedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true),
                CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                UpdatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_EmployerProfiles", x => x.Id);
                table.ForeignKey(
                    name: "FK_EmployerProfiles_AspNetUsers_UserId",
                    column: x => x.UserId,
                    principalTable: "AspNetUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_EmployerProfiles_JobCategories_BusinessCategoryId",
                    column: x => x.BusinessCategoryId,
                    principalTable: "JobCategories",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.SetNull);
            });

        migrationBuilder.CreateTable(
            name: "Skills",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Name = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                SkillCategoryId = table.Column<int>(type: "int", nullable: false),
                IsActive = table.Column<bool>(type: "bit", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Skills", x => x.Id);
                table.ForeignKey(
                    name: "FK_Skills_SkillCategories_SkillCategoryId",
                    column: x => x.SkillCategoryId,
                    principalTable: "SkillCategories",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "Availabilities",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                JobSeekerProfileId = table.Column<int>(type: "int", nullable: false),
                DayOfWeek = table.Column<int>(type: "int", nullable: false),
                StartTime = table.Column<TimeOnly>(type: "time", nullable: false),
                EndTime = table.Column<TimeOnly>(type: "time", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Availabilities", x => x.Id);
                table.ForeignKey(
                    name: "FK_Availabilities_JobSeekerProfiles_JobSeekerProfileId",
                    column: x => x.JobSeekerProfileId,
                    principalTable: "JobSeekerProfiles",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "Educations",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                JobSeekerProfileId = table.Column<int>(type: "int", nullable: false),
                Institution = table.Column<string>(type: "nvarchar(160)", maxLength: 160, nullable: false),
                Qualification = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                FieldOfStudy = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: true),
                StartYear = table.Column<int>(type: "int", nullable: true),
                EndYear = table.Column<int>(type: "int", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Educations", x => x.Id);
                table.ForeignKey(
                    name: "FK_Educations_JobSeekerProfiles_JobSeekerProfileId",
                    column: x => x.JobSeekerProfileId,
                    principalTable: "JobSeekerProfiles",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "JobSeekerPreferredCategories",
            columns: table => new
            {
                JobSeekerProfileId = table.Column<int>(type: "int", nullable: false),
                JobCategoryId = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_JobSeekerPreferredCategories", x => new { x.JobSeekerProfileId, x.JobCategoryId });
                table.ForeignKey(
                    name: "FK_JobSeekerPreferredCategories_JobCategories_JobCategoryId",
                    column: x => x.JobCategoryId,
                    principalTable: "JobCategories",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_JobSeekerPreferredCategories_JobSeekerProfiles_JobSeekerProfileId",
                    column: x => x.JobSeekerProfileId,
                    principalTable: "JobSeekerProfiles",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "PreferredLocations",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                JobSeekerProfileId = table.Column<int>(type: "int", nullable: false),
                LocationName = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_PreferredLocations", x => x.Id);
                table.ForeignKey(
                    name: "FK_PreferredLocations_JobSeekerProfiles_JobSeekerProfileId",
                    column: x => x.JobSeekerProfileId,
                    principalTable: "JobSeekerProfiles",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "WorkExperiences",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                JobSeekerProfileId = table.Column<int>(type: "int", nullable: false),
                JobTitle = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                Company = table.Column<string>(type: "nvarchar(160)", maxLength: 160, nullable: false),
                Description = table.Column<string>(type: "nvarchar(800)", maxLength: 800, nullable: true),
                StartDate = table.Column<DateOnly>(type: "date", nullable: true),
                EndDate = table.Column<DateOnly>(type: "date", nullable: true),
                IsCurrent = table.Column<bool>(type: "bit", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_WorkExperiences", x => x.Id);
                table.ForeignKey(
                    name: "FK_WorkExperiences_JobSeekerProfiles_JobSeekerProfileId",
                    column: x => x.JobSeekerProfileId,
                    principalTable: "JobSeekerProfiles",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "Jobs",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                EmployerProfileId = table.Column<int>(type: "int", nullable: false),
                JobCategoryId = table.Column<int>(type: "int", nullable: false),
                Title = table.Column<string>(type: "nvarchar(160)", maxLength: 160, nullable: false),
                Description = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: false),
                Responsibilities = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                EligibilityRequirements = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                Vacancies = table.Column<int>(type: "int", nullable: false),
                FilledCount = table.Column<int>(type: "int", nullable: false),
                Location = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                Address = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                WorkStartDate = table.Column<DateOnly>(type: "date", nullable: false),
                WorkEndDate = table.Column<DateOnly>(type: "date", nullable: false),
                ShiftStartTime = table.Column<TimeOnly>(type: "time", nullable: false),
                ShiftEndTime = table.Column<TimeOnly>(type: "time", nullable: false),
                WorkPattern = table.Column<int>(type: "int", nullable: false),
                DemandReason = table.Column<int>(type: "int", nullable: false),
                PayType = table.Column<int>(type: "int", nullable: false),
                PayAmount = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                Currency = table.Column<string>(type: "nvarchar(8)", maxLength: 8, nullable: false),
                ExperienceLevel = table.Column<int>(type: "int", nullable: false),
                MinimumAge = table.Column<int>(type: "int", nullable: true),
                ApplicationDeadlineUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                Status = table.Column<int>(type: "int", nullable: false),
                ModerationNote = table.Column<string>(type: "nvarchar(max)", nullable: true),
                CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                UpdatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                PublishedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Jobs", x => x.Id);
                table.ForeignKey(
                    name: "FK_Jobs_EmployerProfiles_EmployerProfileId",
                    column: x => x.EmployerProfileId,
                    principalTable: "EmployerProfiles",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Jobs_JobCategories_JobCategoryId",
                    column: x => x.JobCategoryId,
                    principalTable: "JobCategories",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "JobSeekerSkills",
            columns: table => new
            {
                JobSeekerProfileId = table.Column<int>(type: "int", nullable: false),
                SkillId = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_JobSeekerSkills", x => new { x.JobSeekerProfileId, x.SkillId });
                table.ForeignKey(
                    name: "FK_JobSeekerSkills_JobSeekerProfiles_JobSeekerProfileId",
                    column: x => x.JobSeekerProfileId,
                    principalTable: "JobSeekerProfiles",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_JobSeekerSkills_Skills_SkillId",
                    column: x => x.SkillId,
                    principalTable: "Skills",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "JobApplications",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                JobId = table.Column<int>(type: "int", nullable: false),
                JobSeekerProfileId = table.Column<int>(type: "int", nullable: false),
                CoverNote = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                Status = table.Column<int>(type: "int", nullable: false),
                AppliedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                UpdatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_JobApplications", x => x.Id);
                table.ForeignKey(
                    name: "FK_JobApplications_JobSeekerProfiles_JobSeekerProfileId",
                    column: x => x.JobSeekerProfileId,
                    principalTable: "JobSeekerProfiles",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_JobApplications_Jobs_JobId",
                    column: x => x.JobId,
                    principalTable: "Jobs",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "JobSkills",
            columns: table => new
            {
                JobId = table.Column<int>(type: "int", nullable: false),
                SkillId = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_JobSkills", x => new { x.JobId, x.SkillId });
                table.ForeignKey(
                    name: "FK_JobSkills_Jobs_JobId",
                    column: x => x.JobId,
                    principalTable: "Jobs",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_JobSkills_Skills_SkillId",
                    column: x => x.SkillId,
                    principalTable: "Skills",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "SavedJobs",
            columns: table => new
            {
                JobSeekerProfileId = table.Column<int>(type: "int", nullable: false),
                JobId = table.Column<int>(type: "int", nullable: false),
                SavedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_SavedJobs", x => new { x.JobSeekerProfileId, x.JobId });
                table.ForeignKey(
                    name: "FK_SavedJobs_JobSeekerProfiles_JobSeekerProfileId",
                    column: x => x.JobSeekerProfileId,
                    principalTable: "JobSeekerProfiles",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_SavedJobs_Jobs_JobId",
                    column: x => x.JobId,
                    principalTable: "Jobs",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "ApplicationStatusHistories",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                JobApplicationId = table.Column<int>(type: "int", nullable: false),
                FromStatus = table.Column<int>(type: "int", nullable: true),
                ToStatus = table.Column<int>(type: "int", nullable: false),
                ChangedByUserId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                Note = table.Column<string>(type: "nvarchar(400)", maxLength: 400, nullable: true),
                ChangedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ApplicationStatusHistories", x => x.Id);
                table.ForeignKey(
                    name: "FK_ApplicationStatusHistories_AspNetUsers_ChangedByUserId",
                    column: x => x.ChangedByUserId,
                    principalTable: "AspNetUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.SetNull);
                table.ForeignKey(
                    name: "FK_ApplicationStatusHistories_JobApplications_JobApplicationId",
                    column: x => x.JobApplicationId,
                    principalTable: "JobApplications",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_ApplicationStatusHistories_ChangedByUserId",
            table: "ApplicationStatusHistories",
            column: "ChangedByUserId");

        migrationBuilder.CreateIndex(
            name: "IX_ApplicationStatusHistories_JobApplicationId",
            table: "ApplicationStatusHistories",
            column: "JobApplicationId");

        migrationBuilder.CreateIndex(
            name: "IX_AspNetRoleClaims_RoleId",
            table: "AspNetRoleClaims",
            column: "RoleId");

        migrationBuilder.CreateIndex(
            name: "RoleNameIndex",
            table: "AspNetRoles",
            column: "NormalizedName",
            unique: true,
            filter: "[NormalizedName] IS NOT NULL");

        migrationBuilder.CreateIndex(
            name: "IX_AspNetUserClaims_UserId",
            table: "AspNetUserClaims",
            column: "UserId");

        migrationBuilder.CreateIndex(
            name: "IX_AspNetUserLogins_UserId",
            table: "AspNetUserLogins",
            column: "UserId");

        migrationBuilder.CreateIndex(
            name: "IX_AspNetUserRoles_RoleId",
            table: "AspNetUserRoles",
            column: "RoleId");

        migrationBuilder.CreateIndex(
            name: "EmailIndex",
            table: "AspNetUsers",
            column: "NormalizedEmail");

        migrationBuilder.CreateIndex(
            name: "IX_AspNetUsers_AccountType",
            table: "AspNetUsers",
            column: "AccountType");

        migrationBuilder.CreateIndex(
            name: "UserNameIndex",
            table: "AspNetUsers",
            column: "NormalizedUserName",
            unique: true,
            filter: "[NormalizedUserName] IS NOT NULL");

        migrationBuilder.CreateIndex(
            name: "IX_Availabilities_JobSeekerProfileId_DayOfWeek",
            table: "Availabilities",
            columns: new[] { "JobSeekerProfileId", "DayOfWeek" });

        migrationBuilder.CreateIndex(
            name: "IX_Educations_JobSeekerProfileId",
            table: "Educations",
            column: "JobSeekerProfileId");

        migrationBuilder.CreateIndex(
            name: "IX_EmployerProfiles_ApprovalStatus",
            table: "EmployerProfiles",
            column: "ApprovalStatus");

        migrationBuilder.CreateIndex(
            name: "IX_EmployerProfiles_BusinessCategoryId",
            table: "EmployerProfiles",
            column: "BusinessCategoryId");

        migrationBuilder.CreateIndex(
            name: "IX_EmployerProfiles_UserId",
            table: "EmployerProfiles",
            column: "UserId",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_JobApplications_JobId_JobSeekerProfileId",
            table: "JobApplications",
            columns: new[] { "JobId", "JobSeekerProfileId" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_JobApplications_JobSeekerProfileId",
            table: "JobApplications",
            column: "JobSeekerProfileId");

        migrationBuilder.CreateIndex(
            name: "IX_JobApplications_Status",
            table: "JobApplications",
            column: "Status");

        migrationBuilder.CreateIndex(
            name: "IX_JobCategories_Name",
            table: "JobCategories",
            column: "Name",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Jobs_ApplicationDeadlineUtc",
            table: "Jobs",
            column: "ApplicationDeadlineUtc");

        migrationBuilder.CreateIndex(
            name: "IX_Jobs_EmployerProfileId",
            table: "Jobs",
            column: "EmployerProfileId");

        migrationBuilder.CreateIndex(
            name: "IX_Jobs_JobCategoryId",
            table: "Jobs",
            column: "JobCategoryId");

        migrationBuilder.CreateIndex(
            name: "IX_Jobs_Location",
            table: "Jobs",
            column: "Location");

        migrationBuilder.CreateIndex(
            name: "IX_Jobs_Status",
            table: "Jobs",
            column: "Status");

        migrationBuilder.CreateIndex(
            name: "IX_Jobs_WorkStartDate",
            table: "Jobs",
            column: "WorkStartDate");

        migrationBuilder.CreateIndex(
            name: "IX_JobSeekerPreferredCategories_JobCategoryId",
            table: "JobSeekerPreferredCategories",
            column: "JobCategoryId");

        migrationBuilder.CreateIndex(
            name: "IX_JobSeekerProfiles_UserId",
            table: "JobSeekerProfiles",
            column: "UserId",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_JobSeekerSkills_SkillId",
            table: "JobSeekerSkills",
            column: "SkillId");

        migrationBuilder.CreateIndex(
            name: "IX_JobSkills_SkillId",
            table: "JobSkills",
            column: "SkillId");

        migrationBuilder.CreateIndex(
            name: "IX_Notifications_UserId_IsRead",
            table: "Notifications",
            columns: new[] { "UserId", "IsRead" });

        migrationBuilder.CreateIndex(
            name: "IX_PreferredLocations_JobSeekerProfileId",
            table: "PreferredLocations",
            column: "JobSeekerProfileId");

        migrationBuilder.CreateIndex(
            name: "IX_Reports_ReporterUserId",
            table: "Reports",
            column: "ReporterUserId");

        migrationBuilder.CreateIndex(
            name: "IX_Reports_Status",
            table: "Reports",
            column: "Status");

        migrationBuilder.CreateIndex(
            name: "IX_SavedJobs_JobId",
            table: "SavedJobs",
            column: "JobId");

        migrationBuilder.CreateIndex(
            name: "IX_SkillCategories_Name",
            table: "SkillCategories",
            column: "Name",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Skills_SkillCategoryId_Name",
            table: "Skills",
            columns: new[] { "SkillCategoryId", "Name" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_WorkExperiences_JobSeekerProfileId",
            table: "WorkExperiences",
            column: "JobSeekerProfileId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "ApplicationStatusHistories");

        migrationBuilder.DropTable(
            name: "AspNetRoleClaims");

        migrationBuilder.DropTable(
            name: "AspNetUserClaims");

        migrationBuilder.DropTable(
            name: "AspNetUserLogins");

        migrationBuilder.DropTable(
            name: "AspNetUserRoles");

        migrationBuilder.DropTable(
            name: "AspNetUserTokens");

        migrationBuilder.DropTable(
            name: "Availabilities");

        migrationBuilder.DropTable(
            name: "Educations");

        migrationBuilder.DropTable(
            name: "JobSeekerPreferredCategories");

        migrationBuilder.DropTable(
            name: "JobSeekerSkills");

        migrationBuilder.DropTable(
            name: "JobSkills");

        migrationBuilder.DropTable(
            name: "Notifications");

        migrationBuilder.DropTable(
            name: "PreferredLocations");

        migrationBuilder.DropTable(
            name: "Reports");

        migrationBuilder.DropTable(
            name: "SavedJobs");

        migrationBuilder.DropTable(
            name: "WorkExperiences");

        migrationBuilder.DropTable(
            name: "JobApplications");

        migrationBuilder.DropTable(
            name: "AspNetRoles");

        migrationBuilder.DropTable(
            name: "Skills");

        migrationBuilder.DropTable(
            name: "JobSeekerProfiles");

        migrationBuilder.DropTable(
            name: "Jobs");

        migrationBuilder.DropTable(
            name: "SkillCategories");

        migrationBuilder.DropTable(
            name: "EmployerProfiles");

        migrationBuilder.DropTable(
            name: "AspNetUsers");

        migrationBuilder.DropTable(
            name: "JobCategories");
    }
}
