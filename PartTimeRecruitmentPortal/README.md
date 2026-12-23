# Shiftly — Part-Time Recruitment Portal

Shiftly is an ASP.NET Core MVC application that connects people looking for flexible part-time work with local businesses that need extra staff for weekends, evenings, festivals, sales, and other peak periods.

## Architecture

The solution uses a single ASP.NET Core MVC project with a clear separation of concerns:

- `Controllers` handle HTTP requests, authorization, and view selection.
- `Services` contain job search, applications, matching, profiles, dashboards, and notifications.
- `Models` are Entity Framework Core entities.
- `ViewModels` shape form and page data.
- `Views` are Razor pages using Bootstrap.
- `Data/ApplicationDbContext` maps entities to Microsoft SQL Server.

Authentication uses ASP.NET Core Identity with three roles: `JobSeeker`, `Employer`, and `Admin`.

## Database relationships

- `ApplicationUser` has one optional `JobSeekerProfile` or `EmployerProfile`.
- Job seekers have many skills, education records, experience records, availability slots, preferred locations, and preferred categories.
- Employers have many jobs.
- Jobs belong to one category and many required skills.
- A job seeker can apply once to a job. Applications keep status history.
- Saved jobs, notifications, and reports are stored as separate tables.

Skills and other multi-value data are stored in related tables, not comma-separated columns. Pay uses `decimal(10,2)`. Shift dates use `date`, shift times use `time`, and event timestamps are stored in UTC and displayed in local time.

## Prerequisites

- .NET 11 SDK
- SQL Server Express, or another SQL Server instance
- Visual Studio 2022/2026 or Visual Studio Code

## Configure the connection string

The default connection string points at SQL Server Express:

```text
Server=localhost\SQLEXPRESS;Database=PartTimeRecruitmentDb;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true
```

Update `ConnectionStrings:DefaultConnection` in `appsettings.Development.json`, or store it with user secrets:

```powershell
dotnet user-secrets init
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=localhost\\SQLEXPRESS;Database=PartTimeRecruitmentDb;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true"
```

For production, set the connection string through environment variables and do not enable demo seed data.

## Create and apply migrations

From the project folder:

```powershell
dotnet ef migrations add InitialCreate
dotnet ef database update
```

The application also applies pending migrations on startup.

## Run locally

```powershell
dotnet restore
dotnet run
```

Then open the HTTPS URL shown in the console, usually `https://localhost:7060`.

## Development demo accounts

Demo data is enabled only when `Seed:EnableDemoData` is `true`, which is the Development default. These accounts are for local testing only:

| Role | Email | Password |
| --- | --- | --- |
| Admin | admin@shiftly.local | ShiftlyAdmin!234 |
| Job seeker | seeker@shiftly.local | ShiftlyDemo!234 |
| Employer | employer@shiftly.local | ShiftlyDemo!234 |

Do not use these credentials in production. Production startup seeds roles, categories, and skills only. An admin account is created in production only if `Seed:AdminEmail` and `Seed:AdminPassword` are supplied through secure configuration.

## Main workflows to test

1. Register as a job seeker, complete skills and availability, search jobs, save a job, and apply.
2. Register as an employer, complete the business profile, wait for admin approval if needed, post a shift, and review applicants.
3. Sign in as admin to approve employers, moderate jobs, manage categories, and resolve reports.

## Matching

Match scores are rule-based. The portal compares required skills, availability overlap, location preference, and preferred job category, then explains those factors on the job details page.

## Deferred items

Email notifications are not included in this version. In-app notifications cover application updates, new applicants, moderation decisions, and jobs closing soon.
