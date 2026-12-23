using System.Diagnostics;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using PartTimeRecruitmentPortal.Models;
using PartTimeRecruitmentPortal.Services;

namespace PartTimeRecruitmentPortal.Controllers;

public class HomeController : Controller
{
    private readonly DashboardService _dashboards;
    private readonly ProfileService _profiles;
    private readonly UserManager<ApplicationUser> _userManager;

    public HomeController(DashboardService dashboards, ProfileService profiles, UserManager<ApplicationUser> userManager)
    {
        _dashboards = dashboards;
        _profiles = profiles;
        _userManager = userManager;
    }

    public async Task<IActionResult> Index()
    {
        JobSeekerProfile? seeker = null;
        if (User.Identity?.IsAuthenticated == true)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user?.AccountType == AccountType.JobSeeker)
            {
                seeker = await _profiles.GetSeekerByUserIdAsync(user.Id);
            }
        }

        return View(await _dashboards.GetHomeAsync(seeker));
    }

    public IActionResult About() => View();

    public IActionResult Privacy() => View();

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
