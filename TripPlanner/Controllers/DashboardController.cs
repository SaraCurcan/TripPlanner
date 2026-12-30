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
    public async Task<IActionResult> Index(string? status)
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

        var now = DateTime.Now;
        var dueSoon = await db.Activities
            .Include(a => a.Trip)
            .Where(a => a.AssignedUserId == currentUserId
                     && a.Status != "Done"
                     && a.EndTime >= now
                     && a.EndTime <= now.AddDays(30))
            .OrderBy(a => a.EndTime)
            .ToListAsync();

        var statuses = new[] { "To Do", "In Progress", "Done" };

        IQueryable<Activity> myActivitiesQuery = db.Activities
            .Include(a => a.Trip)
            .Where(a => a.AssignedUserId == currentUserId);

        if (!string.IsNullOrEmpty(status) && statuses.Contains(status))
        {
            myActivitiesQuery = myActivitiesQuery.Where(a => a.Status == status);
        }

        var myActivities = await myActivitiesQuery
            .OrderBy(a => a.EndTime)
            .ToListAsync();

        var statusCounts = await db.Activities
        .Where(a => a.AssignedUserId == currentUserId)
        .GroupBy(a => a.Status)
        .Select(g => new { Status = g.Key, Count = g.Count() })
        .ToDictionaryAsync(x => x.Status, x => x.Count);

        ViewBag.DueSoon = dueSoon;
        ViewBag.UpcomingTrips = upcomingTrips;
        ViewBag.PastTrips = pastTrips;
        ViewBag.CurrentUserId = currentUserId;
        ViewBag.MyActivities = myActivities;
        ViewBag.SelectedStatus = status;
        ViewBag.StatusCounts = statusCounts;
        return View();
    }
}
