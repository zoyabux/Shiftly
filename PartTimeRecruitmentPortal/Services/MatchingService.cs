using PartTimeRecruitmentPortal.Models;
using PartTimeRecruitmentPortal.ViewModels;

namespace PartTimeRecruitmentPortal.Services;

public class MatchingService : IMatchingService
{
    public MatchResultViewModel Evaluate(Job job, JobSeekerProfile seeker)
    {
        var factors = new List<string>();
        var score = 0;

        var requiredSkillIds = job.RequiredSkills.Select(s => s.SkillId).ToHashSet();
        var seekerSkillIds = seeker.Skills.Select(s => s.SkillId).ToHashSet();
        var matchedSkills = job.RequiredSkills
            .Where(s => seekerSkillIds.Contains(s.SkillId))
            .Select(s => s.Skill.Name)
            .ToList();
        var missingSkills = job.RequiredSkills
            .Where(s => !seekerSkillIds.Contains(s.SkillId))
            .Select(s => s.Skill.Name)
            .ToList();

        if (requiredSkillIds.Count == 0)
        {
            score += 25;
            factors.Add("This job does not list required skills, so skill matching is treated as open.");
        }
        else
        {
            var skillScore = (int)Math.Round(40.0 * matchedSkills.Count / requiredSkillIds.Count);
            score += skillScore;
            factors.Add($"Skills: {matchedSkills.Count} of {requiredSkillIds.Count} required skills match.");
        }

        var availabilityScore = ScoreAvailability(job, seeker, factors);
        score += availabilityScore;

        var locationScore = ScoreLocation(job, seeker, factors);
        score += locationScore;

        var preferredCategoryIds = seeker.PreferredCategories.Select(c => c.JobCategoryId).ToHashSet();
        if (preferredCategoryIds.Count == 0)
        {
            score += 8;
            factors.Add("No preferred categories are set, so category preference is neutral.");
        }
        else if (preferredCategoryIds.Contains(job.JobCategoryId))
        {
            score += 15;
            factors.Add("The job category matches one of your preferred categories.");
        }
        else
        {
            factors.Add("The job category is outside your preferred categories.");
        }

        score = Math.Clamp(score, 0, 100);
        var label = score >= 75 ? "Strong match" : score >= 50 ? "Good match" : score >= 30 ? "Partial match" : "Low match";

        return new MatchResultViewModel
        {
            Score = score,
            Label = label,
            Factors = factors,
            MatchedSkills = matchedSkills,
            MissingSkills = missingSkills
        };
    }

    public int CalculateProfileCompletion(JobSeekerProfile profile)
    {
        var points = 0;
        if (!string.IsNullOrWhiteSpace(profile.FullName)) points += 15;
        if (!string.IsNullOrWhiteSpace(profile.Phone)) points += 10;
        if (!string.IsNullOrWhiteSpace(profile.Location)) points += 10;
        if (!string.IsNullOrWhiteSpace(profile.Bio)) points += 10;
        if (profile.Skills.Count > 0) points += 20;
        if (profile.Availabilities.Count > 0) points += 15;
        if (profile.PreferredLocations.Count > 0) points += 10;
        if (profile.PreferredCategories.Count > 0) points += 5;
        if (profile.Education.Count > 0 || profile.Experience.Count > 0) points += 5;
        return Math.Min(points, 100);
    }

    private static int ScoreAvailability(Job job, JobSeekerProfile seeker, List<string> factors)
    {
        if (seeker.Availabilities.Count == 0)
        {
            factors.Add("Add weekly availability to improve schedule matching.");
            return 8;
        }

        var overlappingDays = 0;
        var checkedDays = 0;
        for (var date = job.WorkStartDate; date <= job.WorkEndDate; date = date.AddDays(1))
        {
            checkedDays++;
            var slots = seeker.Availabilities.Where(a => a.DayOfWeek == date.DayOfWeek);
            if (slots.Any(slot => Overlaps(job.ShiftStartTime, job.ShiftEndTime, slot.StartTime, slot.EndTime)))
            {
                overlappingDays++;
            }

            if (checkedDays >= 14)
            {
                break;
            }
        }

        if (checkedDays == 0)
        {
            return 0;
        }

        var ratio = overlappingDays / (double)checkedDays;
        var availabilityScore = (int)Math.Round(30 * ratio);
        factors.Add(overlappingDays > 0
            ? $"Availability: your schedule overlaps this shift on {overlappingDays} of {checkedDays} checked work days."
            : "Availability: none of your saved time slots overlap this shift.");
        return availabilityScore;
    }

    private static int ScoreLocation(Job job, JobSeekerProfile seeker, List<string> factors)
    {
        var preferred = seeker.PreferredLocations.Select(l => l.LocationName).ToList();
        if (!string.IsNullOrWhiteSpace(seeker.Location))
        {
            preferred.Add(seeker.Location);
        }

        if (preferred.Count == 0)
        {
            factors.Add("No preferred locations are set.");
            return 5;
        }

        var jobLocation = job.Location.Trim();
        var matched = preferred.Any(p =>
            jobLocation.Contains(p.Trim(), StringComparison.OrdinalIgnoreCase) ||
            p.Contains(jobLocation, StringComparison.OrdinalIgnoreCase));

        if (matched)
        {
            factors.Add("Location: the job location matches your profile or preferred locations.");
            return 15;
        }

        factors.Add("Location: the job is outside your preferred locations.");
        return 0;
    }

    private static bool Overlaps(TimeOnly jobStart, TimeOnly jobEnd, TimeOnly slotStart, TimeOnly slotEnd)
    {
        var jobOvernight = jobEnd <= jobStart;
        var slotOvernight = slotEnd <= slotStart;

        if (!jobOvernight && !slotOvernight)
        {
            return jobStart < slotEnd && slotStart < jobEnd;
        }

        return true;
    }
}
