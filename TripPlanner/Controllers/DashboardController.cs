using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TripPlanner.Data;
using TripPlanner.Models;

namespace TripPlanner.Controllers;

[Authorize(Roles = "Admin,Member")]
public class DashboardController : Controller
{
    private readonly ApplicationDbContext db;
    private readonly UserManager<ApplicationUser> _userManager;

    public DashboardController(
        ApplicationDbContext context,
        UserManager<ApplicationUser> userManager)
    {
        db = context;
        _userManager = userManager;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var currentUserId = _userManager.GetUserId(User);

        var userTrips = db.Trips
         .Where(t => t.OrganizerId == currentUserId
                  || t.Participants.Any(p => p.Id == currentUserId));

        var upcomingTrips = await userTrips
           .Where(t => t.EndDate >= DateTime.Today)
           .OrderBy(t => t.StartDate)
           .ToListAsync();

        var pastTrips = await userTrips
            .Where(t => t.EndDate < DateTime.Today)
            .OrderByDescending(t => t.StartDate)
            .ToListAsync();

        ViewBag.UpcomingTrips = upcomingTrips;
        ViewBag.PastTrips = pastTrips;
        ViewBag.CurrentUserId = currentUserId;
        return View();
    }
}
