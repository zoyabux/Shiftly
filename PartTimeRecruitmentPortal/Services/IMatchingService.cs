using PartTimeRecruitmentPortal.Models;
using PartTimeRecruitmentPortal.ViewModels;

namespace PartTimeRecruitmentPortal.Services;

public interface IMatchingService
{
    MatchResultViewModel Evaluate(Job job, JobSeekerProfile seeker);
    int CalculateProfileCompletion(JobSeekerProfile profile);
}
