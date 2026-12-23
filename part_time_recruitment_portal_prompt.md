# Project Prompt: Part-Time Recruitment Portal

## Role

Act as a senior .NET solution architect, ASP.NET Core MVC developer,
UI/UX designer, and SQL Server database designer. Build a complete,
responsive **Part-Time Recruitment Portal** using the technology stack
and requirements below.

## 1. Project Overview

Create a web application that connects people looking for part-time work
with businesses that need temporary or flexible staff.

The platform should support businesses such as: - Retail shops and
shopping malls - Supermarkets and grocery stores - Restaurants, cafés,
and food outlets - Event venues and event-management companies -
Warehouses and logistics businesses - Other businesses with changing
staffing requirements

Businesses often experience changes in customer footfall depending on
the day, time, and season. For example: - Weekday footfall may be lower,
while weekends are busier. - Evening hours may require more employees
than mornings or afternoons. - Festivals, holidays, sales, and special
events can create temporary spikes in demand.

The portal should help businesses quickly publish part-time vacancies
for the hours or dates when they need additional staff. Job seekers
should be able to discover and apply for opportunities that match their
skills, availability, preferred location, and interests.

## 2. Technology Stack --- Mandatory

Use the following technologies:

-   **Backend:** C#
-   **Framework:** ASP.NET Core MVC
-   **Frontend:** Razor Views, HTML5, CSS3, JavaScript, and Bootstrap
-   **ORM:** Entity Framework Core
-   **Database:** Microsoft SQL Server
-   **Architecture:** MVC with a clean separation of concerns
-   **Authentication:** ASP.NET Core Identity
-   **IDE compatibility:** Visual Studio and Visual Studio Code

Do not replace MVC with Blazor, React, Angular, or a different backend
framework. Keep the application understandable, maintainable, and
suitable for a student/developer project.

## 3. User Roles

Implement role-based access for the following users.

### A. Job Seeker

A job seeker should be able to: - Register, log in, and log out. -
Create and edit a profile. - Add skills, education, experience, and a
short introduction. - Set preferred job locations. - Specify
availability by day and time slot. - Search and browse part-time jobs. -
Filter jobs by skill, category, location, date, shift, pay range, and
job type. - View complete job details. - Apply for a job. - Track
application status. - Save/bookmark jobs. - View application history. -
Withdraw an application where the application is still eligible for
withdrawal. - Receive notifications about application updates.

### B. Employer / Business

An employer should be able to: - Register and log in as a business. -
Create and manage a business profile. - Add business name, business
type, address, contact details, and description. - Create, edit,
publish, pause, close, and delete job listings where appropriate. -
Specify the number of workers required. - Define the job role,
responsibilities, required skills, and experience level. - Specify the
work date or date range. - Specify shift start and end times. - Mark
jobs as weekday, weekend, evening, overnight, festival-season, or
event-based opportunities. - Set payment details, such as hourly pay,
daily pay, or fixed shift pay. - Define eligibility requirements and
application deadlines. - View applicants for each vacancy. - Review
applicant profiles and skills. - Shortlist, reject, or select
applicants. - Update application statuses. - View hiring and job-posting
history.

### C. Administrator

An administrator should be able to: - View and manage job seekers and
employers. - Review, approve, reject, or deactivate business accounts if
moderation is enabled. - View, approve, suspend, or remove job
listings. - Manage job categories and skill categories. - View
applications and platform activity. - Handle reports or complaints. -
Access a dashboard with basic platform statistics.

## 4. Core Functional Modules

### Module 1: Authentication and Authorization

-   Registration and login for job seekers and employers.
-   Role-based authorization.
-   Secure password storage through ASP.NET Core Identity.
-   Profile completion after registration.
-   Restrict each role to its permitted pages and actions.

### Module 2: Job Seeker Profile

Include fields such as: - Full name - Email and phone number - Profile
photo (optional) - Location - Skills - Education - Experience - Short
bio - Preferred job categories - Preferred work locations - Weekly
availability

Allow users to add multiple skills and multiple availability slots.

### Module 3: Employer Profile

Include: - Business name - Business category - Business description -
Address and location - Contact person - Email and phone - Website or
social link (optional) - Verification or approval status

### Module 4: Job Posting

Each job listing should support: - Job title - Job description -
Business/employer - Job category - Required skills - Number of
vacancies - Work location - Work date or date range - Shift start time
and end time - Work pattern: weekday, weekend, evening, overnight,
festival, event, or flexible - Pay type: hourly, daily, or fixed - Pay
amount and currency - Experience requirement - Minimum age, only if
legally appropriate and configurable - Application deadline - Job
status: draft, published, paused, filled, closed, or expired

A business must be able to create multiple shifts or job postings for
different periods of increased demand.

### Module 5: Job Search and Discovery

Build a job search page with: - Keyword search - Skill-based search -
Location search - Category filter - Date filter - Day-of-week filter -
Shift/time filter - Pay range filter - Job type filter - Sort by newest,
pay, or relevance

Display jobs as clean cards containing the title, business name,
location, shift, pay, required skills, and application deadline.

Include pagination and useful empty states.

### Module 6: Job Applications

-   Job seekers can apply to published and active jobs.
-   Prevent duplicate applications to the same job by the same user.
-   Store application date and current status.
-   Employers can review applicants and update their status.
-   Suggested statuses: Submitted, Under Review, Shortlisted, Selected,
    Rejected, Withdrawn.
-   Show status history or timestamps where practical.

### Module 7: Availability Matching

Allow job seekers to define the days and time slots when they can work.

When displaying jobs, prioritize or highlight opportunities that overlap
with a job seeker's availability. Also compare job-required skills with
the seeker's skills.

For the first version, implement transparent rule-based matching: -
Skill overlap - Availability overlap - Location preference - Preferred
job category

Display a simple match indicator and explain the factors behind it. Do
not claim that matching is AI-powered unless an actual AI integration is
implemented.

### Module 8: Seasonal and Peak-Demand Hiring

Support temporary hiring for: - Weekends - Evening rush hours - Public
holidays - Festival seasons - Shopping sales - Special events -
Short-term business requirements

Employers should be able to specify the reason or demand period for a
vacancy. Job seekers should be able to filter for temporary, seasonal,
weekend, and evening work.

### Module 9: Dashboards

**Job seeker dashboard:** - Profile completion - Recommended/matching
jobs - Saved jobs - Recent applications - Application status updates -
Upcoming shifts, if selected for jobs

**Employer dashboard:** - Active job listings - Number of applicants -
Vacancies filled - Pending applications - Jobs needing attention - Quick
action to post a new job

**Admin dashboard:** - Total users - Total employers - Active job
listings - Total applications - Pending approvals or reports

### Module 10: Notifications

Implement in-app notifications for important events, such as: -
Application submitted - Application shortlisted, selected, or rejected -
New applicant received - Job listing approved or rejected - Job closing
soon

Email notifications can be added as an optional later enhancement.

## 5. Suggested Database Design

Use SQL Server with Entity Framework Core Code First migrations. Design
normalized entities and appropriate relationships.

Suggested entities: 1. ApplicationUser --- ASP.NET Core Identity user 2.
JobSeekerProfile 3. EmployerProfile 4. Skill 5. JobSeekerSkill ---
many-to-many join 6. Job 7. JobSkill --- many-to-many join 8.
JobApplication 9. Availability 10. SavedJob 11. JobCategory 12.
Notification 13. ApplicationStatusHistory --- optional 14. Report ---
optional

Define primary keys, foreign keys, navigation properties, required
fields, sensible indexes, and delete behaviors. Avoid storing
comma-separated skills or other multi-value data in a single database
column.

Use decimal types for payment amounts and appropriate date/time types
for shifts. Store timestamps consistently and handle display in the
user's local time zone where required.

## 6. UI/UX Requirements

Create a modern, professional, responsive interface.

### Public pages

-   Home page
-   About the platform
-   Browse jobs
-   Job details
-   Employer information
-   Login
-   Registration

### Design direction

-   Clean and trustworthy recruitment-platform appearance.
-   Simple navigation with clear calls to action.
-   Responsive layouts for desktop, tablet, and mobile.
-   Consistent typography, spacing, buttons, cards, and form styles.
-   Accessible labels, validation messages, and keyboard-friendly
    controls.
-   Useful loading, success, error, and empty states.

### Home page content

The home page should clearly communicate the platform's value: - Find
flexible part-time work that fits your schedule. - Help local businesses
find extra staff when they need them. - Discover weekend, evening,
seasonal, and festival opportunities.

Include prominent actions such as **Find Part-Time Jobs** and **Post a
Job**.

## 7. Validation, Security, and Reliability

-   Use server-side validation with data annotations or appropriate
    validation classes.
-   Use client-side validation as a usability enhancement, not as a
    replacement for server validation.
-   Enforce authorization in controllers and, where appropriate,
    resource ownership checks.
-   Employers must only manage their own business profiles, jobs, and
    applicants.
-   Job seekers must only manage their own profiles, saved jobs, and
    applications.
-   Protect against common web vulnerabilities using ASP.NET Core
    security practices.
-   Use anti-forgery validation for form submissions.
-   Never store plain-text passwords.
-   Do not expose sensitive user information.
-   Use configuration and user secrets/environment variables for
    connection strings.
-   Add logging and meaningful error handling.
-   Do not seed production with demo users or insecure default
    credentials.

## 8. Development Approach

Build the application in manageable phases. Do not generate an
unstructured collection of files all at once.

### Phase 1 --- Project Setup

-   Create an ASP.NET Core MVC project.
-   Configure Entity Framework Core and SQL Server.
-   Configure ASP.NET Core Identity.
-   Set up the folder structure and dependency injection.
-   Create the initial database context and first migration.

### Phase 2 --- Authentication and Profiles

-   Implement registration, login, logout, and role management.
-   Build job seeker and employer profiles.
-   Add profile editing and validation.

### Phase 3 --- Job Management

-   Implement job categories and skills.
-   Build employer job creation and management.
-   Add job status and shift information.

### Phase 4 --- Job Search

-   Build job listings and job details.
-   Implement keyword search and filters.
-   Add sorting and pagination.

### Phase 5 --- Applications

-   Implement applying, saving jobs, and application tracking.
-   Build employer applicant management.
-   Add application status updates.

### Phase 6 --- Matching and Dashboards

-   Implement skills and availability matching.
-   Build job seeker and employer dashboards.
-   Add admin dashboard and moderation features.

### Phase 7 --- Notifications and Polish

-   Add in-app notifications.
-   Improve responsive design and accessibility.
-   Add logging, error handling, and security checks.
-   Test important user journeys.

## 9. Expected Deliverables

Produce: - Complete ASP.NET Core MVC source code. - SQL Server database
integration through Entity Framework Core. - Entity models and
DbContext. - EF Core migrations. - Controllers, services, and Razor
Views. - Authentication and role-based authorization. - Responsive CSS
and JavaScript. - Seed data for safe development/demo use only, disabled
or clearly separated from production. - A README with setup
instructions. - Instructions for configuring the SQL Server connection
string. - Commands to create and apply migrations. - Instructions to run
the application locally. - A brief explanation of the database
relationships and project architecture.

## 10. Important Instructions for the Developer / AI Coding Assistant

1.  First inspect the existing solution and its files. If this is a new
    project, explain the project creation steps.
2.  Before implementation, present the proposed architecture, folder
    structure, database entities, and relationships.
3.  Build one phase at a time and keep the application runnable after
    each phase.
4.  Create complete, working code rather than pseudocode or placeholder
    methods.
5.  Do not silently omit requested features. If a feature is deferred,
    clearly identify it and explain why.
6.  Use dependency injection and keep controllers focused; move business
    logic into services where appropriate.
7.  Use async/await for database operations.
8.  Use EF Core LINQ queries rather than raw SQL unless there is a clear
    reason.
9.  Add migrations whenever the database schema changes and explain how
    to apply them.
10. Include validation and authorization checks for every important
    create, update, delete, and application action.
11. Explain where each file belongs and how the pieces connect.
12. After each phase, provide the files changed, commands to run, manual
    test steps, and any known limitations.
13. Do not claim that the application is complete or secure without
    testing it.
14. Ask before introducing paid services, external APIs, or unnecessary
    complexity.

## 11. Definition of Done

The first complete version is ready when: - A job seeker can register,
create a profile, add skills and availability, search jobs, save jobs,
and apply. - An employer can register, create a business profile, post
jobs for specific days and shifts, and manage applicants. - Job seekers
can filter jobs by skills, location, schedule, and pay. - The platform
can identify basic matches between job requirements and seeker
skills/availability. - Users can see their application statuses. -
Admins can manage users, job listings, categories, and reports. - Data
persists correctly in Microsoft SQL Server through Entity Framework
Core. - The website works responsively and the main workflows have been
tested.

**Project objective:** Build a practical, extensible part-time
recruitment platform that helps businesses respond to fluctuating
footfall and staffing demand while helping people find flexible work
that matches their skills and availability.
