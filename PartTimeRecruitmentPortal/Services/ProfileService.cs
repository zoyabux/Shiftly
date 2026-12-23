using Microsoft.EntityFrameworkCore;
using PartTimeRecruitmentPortal.Data;
using PartTimeRecruitmentPortal.Models;
using PartTimeRecruitmentPortal.ViewModels;

namespace PartTimeRecruitmentPortal.Services;

public class ProfileService
{
    private readonly ApplicationDbContext _db;
    private readonly FileStorageService _files;
    private readonly IMatchingService _matching;

    public ProfileService(ApplicationDbContext db, FileStorageService files, IMatchingService matching)
    {
        _db = db;
        _files = files;
        _matching = matching;
    }

    public Task<JobSeekerProfile?> GetSeekerByUserIdAsync(string userId) =>
        _db.JobSeekerProfiles
            .Include(p => p.Skills).ThenInclude(s => s.Skill)
            .Include(p => p.Education)
            .Include(p => p.Experience)
            .Include(p => p.Availabilities)
            .Include(p => p.PreferredLocations)
            .Include(p => p.PreferredCategories).ThenInclude(c => c.JobCategory)
            .Include(p => p.User)
            .FirstOrDefaultAsync(p => p.UserId == userId);

    public Task<EmployerProfile?> GetEmployerByUserIdAsync(string userId) =>
        _db.EmployerProfiles
            .Include(p => p.BusinessCategory)
            .Include(p => p.User)
            .FirstOrDefaultAsync(p => p.UserId == userId);

    public async Task EnsureSeekerProfileAsync(ApplicationUser user)
    {
        if (await _db.JobSeekerProfiles.AnyAsync(p => p.UserId == user.Id))
        {
            return;
        }

        _db.JobSeekerProfiles.Add(new JobSeekerProfile
        {
            UserId = user.Id,
            FullName = user.FullName,
            Phone = user.PhoneNumber
        });
        await _db.SaveChangesAsync();
    }

    public async Task EnsureEmployerProfileAsync(ApplicationUser user, string businessName)
    {
        if (await _db.EmployerProfiles.AnyAsync(p => p.UserId == user.Id))
        {
            return;
        }

        _db.EmployerProfiles.Add(new EmployerProfile
        {
            UserId = user.Id,
            BusinessName = businessName,
            ContactPerson = user.FullName,
            ContactEmail = user.Email,
            Phone = user.PhoneNumber,
            ApprovalStatus = EmployerApprovalStatus.Pending
        });
        await _db.SaveChangesAsync();
    }

    public async Task<JobSeekerProfileViewModel> BuildSeekerFormAsync(JobSeekerProfile profile)
    {
        return new JobSeekerProfileViewModel
        {
            Id = profile.Id,
            FullName = profile.FullName,
            Phone = profile.Phone,
            Location = profile.Location,
            Bio = profile.Bio,
            DateOfBirth = profile.DateOfBirth,
            ExistingPhotoPath = profile.PhotoPath,
            SelectedSkillIds = profile.Skills.Select(s => s.SkillId).ToList(),
            SelectedCategoryIds = profile.PreferredCategories.Select(c => c.JobCategoryId).ToList(),
            PreferredLocationsText = string.Join(", ", profile.PreferredLocations.Select(l => l.LocationName)),
            AvailableSkills = await _db.Skills.Where(s => s.IsActive).OrderBy(s => s.Name).ToListAsync(),
            AvailableCategories = await _db.JobCategories.Where(c => c.IsActive).OrderBy(c => c.Name).ToListAsync(),
            Education = profile.Education.ToList(),
            Experience = profile.Experience.ToList(),
            Availabilities = profile.Availabilities.OrderBy(a => a.DayOfWeek).ThenBy(a => a.StartTime).ToList(),
            CompletionPercent = _matching.CalculateProfileCompletion(profile)
        };
    }

    public async Task UpdateSeekerAsync(JobSeekerProfile profile, JobSeekerProfileViewModel model)
    {
        profile.FullName = model.FullName.Trim();
        profile.Phone = model.Phone;
        profile.Location = model.Location;
        profile.Bio = model.Bio;
        profile.DateOfBirth = model.DateOfBirth;
        profile.UpdatedAtUtc = DateTime.UtcNow;
        profile.User.FullName = profile.FullName;
        profile.User.PhoneNumber = profile.Phone;

        var photoPath = await _files.SaveProfilePhotoAsync(model.Photo, profile.UserId);
        if (photoPath is not null)
        {
            profile.PhotoPath = photoPath;
        }

        var currentSkills = await _db.JobSeekerSkills.Where(s => s.JobSeekerProfileId == profile.Id).ToListAsync();
        _db.JobSeekerSkills.RemoveRange(currentSkills);
        foreach (var skillId in model.SelectedSkillIds.Distinct())
        {
            _db.JobSeekerSkills.Add(new JobSeekerSkill { JobSeekerProfileId = profile.Id, SkillId = skillId });
        }

        var currentCategories = await _db.JobSeekerPreferredCategories.Where(c => c.JobSeekerProfileId == profile.Id).ToListAsync();
        _db.JobSeekerPreferredCategories.RemoveRange(currentCategories);
        foreach (var categoryId in model.SelectedCategoryIds.Distinct())
        {
            _db.JobSeekerPreferredCategories.Add(new JobSeekerPreferredCategory { JobSeekerProfileId = profile.Id, JobCategoryId = categoryId });
        }

        var currentLocations = await _db.PreferredLocations.Where(l => l.JobSeekerProfileId == profile.Id).ToListAsync();
        _db.PreferredLocations.RemoveRange(currentLocations);
        foreach (var location in SplitLocations(model.PreferredLocationsText))
        {
            _db.PreferredLocations.Add(new PreferredLocation { JobSeekerProfileId = profile.Id, LocationName = location });
        }

        await _db.SaveChangesAsync();
    }

    public async Task UpdateEmployerAsync(EmployerProfile profile, EmployerProfileViewModel model)
    {
        profile.BusinessName = model.BusinessName.Trim();
        profile.BusinessCategoryId = model.BusinessCategoryId;
        profile.Description = model.Description;
        profile.Address = model.Address;
        profile.Location = model.Location;
        profile.ContactPerson = model.ContactPerson;
        profile.ContactEmail = model.ContactEmail;
        profile.Phone = model.Phone;
        profile.Website = model.Website;
        profile.SocialLink = model.SocialLink;
        profile.UpdatedAtUtc = DateTime.UtcNow;
        await _db.SaveChangesAsync();
    }

    public async Task AddEducationAsync(int profileId, EducationInputViewModel model)
    {
        _db.Educations.Add(new Education
        {
            JobSeekerProfileId = profileId,
            Institution = model.Institution.Trim(),
            Qualification = model.Qualification.Trim(),
            FieldOfStudy = model.FieldOfStudy,
            StartYear = model.StartYear,
            EndYear = model.EndYear
        });
        await _db.SaveChangesAsync();
    }

    public async Task DeleteEducationAsync(int profileId, int educationId)
    {
        var item = await _db.Educations.FirstOrDefaultAsync(e => e.Id == educationId && e.JobSeekerProfileId == profileId);
        if (item is not null)
        {
            _db.Educations.Remove(item);
            await _db.SaveChangesAsync();
        }
    }

    public async Task AddExperienceAsync(int profileId, ExperienceInputViewModel model)
    {
        _db.WorkExperiences.Add(new WorkExperience
        {
            JobSeekerProfileId = profileId,
            JobTitle = model.JobTitle.Trim(),
            Company = model.Company.Trim(),
            Description = model.Description,
            StartDate = model.StartDate,
            EndDate = model.IsCurrent ? null : model.EndDate,
            IsCurrent = model.IsCurrent
        });
        await _db.SaveChangesAsync();
    }

    public async Task DeleteExperienceAsync(int profileId, int experienceId)
    {
        var item = await _db.WorkExperiences.FirstOrDefaultAsync(e => e.Id == experienceId && e.JobSeekerProfileId == profileId);
        if (item is not null)
        {
            _db.WorkExperiences.Remove(item);
            await _db.SaveChangesAsync();
        }
    }

    public async Task AddAvailabilityAsync(int profileId, AvailabilityInputViewModel model)
    {
        if (model.EndTime == model.StartTime)
        {
            throw new InvalidOperationException("Availability end time must be different from the start time.");
        }

        _db.Availabilities.Add(new Availability
        {
            JobSeekerProfileId = profileId,
            DayOfWeek = model.DayOfWeek,
            StartTime = model.StartTime,
            EndTime = model.EndTime
        });
        await _db.SaveChangesAsync();
    }

    public async Task DeleteAvailabilityAsync(int profileId, int availabilityId)
    {
        var item = await _db.Availabilities.FirstOrDefaultAsync(a => a.Id == availabilityId && a.JobSeekerProfileId == profileId);
        if (item is not null)
        {
            _db.Availabilities.Remove(item);
            await _db.SaveChangesAsync();
        }
    }

    private static IEnumerable<string> SplitLocations(string? text) =>
        (text ?? string.Empty)
            .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Distinct(StringComparer.OrdinalIgnoreCase);
}
