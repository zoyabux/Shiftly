namespace PartTimeRecruitmentPortal.Models;

public enum AccountType
{
    JobSeeker = 1,
    Employer = 2,
    Admin = 3
}

public enum EmployerApprovalStatus
{
    Pending = 1,
    Approved = 2,
    Rejected = 3,
    Deactivated = 4
}

public enum JobStatus
{
    Draft = 1,
    Published = 2,
    Paused = 3,
    Filled = 4,
    Closed = 5,
    Expired = 6,
    Suspended = 7
}

public enum PayType
{
    Hourly = 1,
    Daily = 2,
    Fixed = 3
}

public enum ExperienceLevel
{
    Any = 1,
    Entry = 2,
    Intermediate = 3,
    Experienced = 4
}

[Flags]
public enum WorkPattern
{
    None = 0,
    Weekday = 1,
    Weekend = 2,
    Evening = 4,
    Overnight = 8,
    Festival = 16,
    Event = 32,
    Flexible = 64,
    Seasonal = 128,
    Holiday = 256,
    Sale = 512
}

public enum DemandReason
{
    General = 1,
    WeekendRush = 2,
    EveningRush = 3,
    PublicHoliday = 4,
    FestivalSeason = 5,
    ShoppingSale = 6,
    SpecialEvent = 7,
    ShortTerm = 8
}

public enum ApplicationStatus
{
    Submitted = 1,
    UnderReview = 2,
    Shortlisted = 3,
    Selected = 4,
    Rejected = 5,
    Withdrawn = 6
}

public enum ReportTargetType
{
    Job = 1,
    Employer = 2,
    JobSeeker = 3
}

public enum ReportStatus
{
    Open = 1,
    InReview = 2,
    Resolved = 3,
    Dismissed = 4
}

public enum NotificationType
{
    ApplicationSubmitted = 1,
    ApplicationStatusChanged = 2,
    NewApplicant = 3,
    JobModerated = 4,
    JobClosingSoon = 5,
    EmployerModerated = 6,
    General = 7
}

public enum ShiftPeriod
{
    Any = 0,
    Morning = 1,
    Afternoon = 2,
    Evening = 3,
    Overnight = 4
}
