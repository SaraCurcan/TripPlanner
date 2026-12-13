using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Build.Framework;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ValueGeneration.Internal;
using TripPlanner.Data;
using TripPlanner.Models;


namespace TripPlanner.Controllers;

[Authorize(Roles = "Admin,Member")]
public class TripsController : Controller
{
    private readonly ApplicationDbContext db;
    private readonly UserManager<ApplicationUser> _userManager;

    public TripsController(
 ApplicationDbContext context,
 UserManager<ApplicationUser> userManager

 )
    {
        db = context;
        _userManager = userManager;

    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        if (TempData.ContainsKey("message"))
        {
            ViewBag.Message = TempData["message"];
        }

        var trips = await (from trip in db.Trips.Include(t => t.Organizer)
                           orderby trip.StartDate
                           select trip).ToListAsync();

        ViewBag.Trips = trips;
        ViewBag.CurrentUserId = _userManager.GetUserId(User);
        ViewBag.IsAdmin = User.IsInRole("Admin");
        return View();
    }

    [HttpGet]
    public async Task<IActionResult> Show(int id)
    {
        Trip? trip = await db.Trips
            .Include(t=>t.Organizer)
            .Include(t => t.Participants)
            .Include(t => t.Activities)
                .ThenInclude(a => a.AssignedUser)
            .FirstOrDefaultAsync(t => t.Id == id);
        if (trip is null)
        {
            return NotFound();
        }
        ViewBag.CurrentUserId = _userManager.GetUserId(User);
        ViewBag.IsAdmin = User.IsInRole("Admin");
        ViewBag.users = await GetAvailableUsers(trip);
        return View(trip);
    }


    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        Trip? trip = await db.Trips.FindAsync(id);
        if (trip is null)
        {
            return NotFound();
        }
        var currUserId = _userManager.GetUserId(User);
        if (trip.OrganizerId != currUserId && !User.IsInRole("Admin"))
        {
            TempData["message"] = "You do not have permission to modify this trip";
            TempData["messageType"] = "alert-danger";
            return RedirectToAction("Index");

        }
        return View(trip);
    }


    [HttpPost]
    public async Task<IActionResult> Edit(int id, Trip requestTrip)
    {
        Trip? trip = await db.Trips.FindAsync(id);
        if (trip is null)
        {
            return NotFound();
        }

        var currUserId = _userManager.GetUserId(User);
        if (trip.OrganizerId != currUserId && !User.IsInRole("Admin"))
        {
            TempData["message"] = "You do not have permission to modify this trip";
            TempData["messageType"] = "alert-danger";
            return RedirectToAction("Index");

        }
        requestTrip.Id = id;

        if (requestTrip.StartDate.HasValue && requestTrip.EndDate.HasValue
            && requestTrip.EndDate < requestTrip.StartDate)
        {
            ModelState.AddModelError("EndDate", "The end date cannot be before the start date");
        }

        if (ModelState.IsValid)
        {
            trip.Title = requestTrip.Title;
            trip.Destination = requestTrip.Destination;
            trip.Description = requestTrip.Description;
            trip.StartDate = requestTrip.StartDate;
            trip.EndDate = requestTrip.EndDate;

            await db.SaveChangesAsync();
            TempData["message"] = "Successfully modified";
            return RedirectToAction("Index");
        }
        else
        {
            return View(requestTrip);
        }

    }

    [HttpGet]
    public IActionResult New()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> New(Trip trip)
    {
        trip.OrganizerId = _userManager.GetUserId(User);

        if (trip.StartDate.HasValue && trip.EndDate.HasValue
            && trip.EndDate < trip.StartDate)
        {
            ModelState.AddModelError("EndDate", "The end date cannot be before the start date");
        }

        if (ModelState.IsValid)
        {
            db.Trips.Add(trip);
            await db.SaveChangesAsync();
            TempData["message"] = "New trip was created";
            return RedirectToAction("Index");
        }
        else
        {
            return View(trip);
        }
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        Trip? trip = await db.Trips.FindAsync(id);
        if (trip is null)
        {
            return NotFound();
        }

        var currUserId = _userManager.GetUserId(User);
        if (trip.OrganizerId != currUserId && !User.IsInRole("Admin"))
        {
            TempData["message"] = "You do not have permission to delete this trip";
            TempData["messageType"] = "alert-danger";
            return RedirectToAction("Index");

        }

        db.Trips.Remove(trip);
        await db.SaveChangesAsync();
        TempData["message"] = "Trip was deleted";
        return RedirectToAction("Index");
    }

    [HttpPost]
    public async Task<IActionResult> RemoveParticipant(int id, string userId)
    {
        Trip? trip = await db.Trips
            .Include(t => t.Participants)
            .FirstOrDefaultAsync(t => t.Id == id);

        if (trip is null)
        {
            return NotFound();
        }

        var currentUserId = _userManager.GetUserId(User);
        if (trip.OrganizerId != currentUserId)
        {
            TempData["message"] = "You do not have permission to delete this participant";
            TempData["messageType"] = "alert-danger";
            return RedirectToAction("Show");
        }

        var remUser = trip.Participants.FirstOrDefault(p => p.Id == userId);
        if (remUser is not null)
        {
            trip.Participants.Remove(remUser);
            await db.SaveChangesAsync();
        }

        return RedirectToAction("Show", new { id });

    }

    [NonAction]
    public async Task<List<ApplicationUser>> GetAvailableUsers(Trip trip)
    {
        var alreadyParticipants = trip.Participants.Select(p=> p.Id).ToList();

        return await db.Users
            .Where(u => u.Id != trip.OrganizerId && !alreadyParticipants.Contains(u.Id))
            .OrderBy(u=> u.Email)
            .ToListAsync();
    }



    [HttpPost]
    public async Task<IActionResult> AddParticipant(int id, string userId)
    {
        Trip? trip = await db.Trips
            .Include(t => t.Participants)
            .FirstOrDefaultAsync(t => t.Id == id);
        if (trip is null)
        {
            return NotFound();
        }

        var currentUserId = _userManager.GetUserId(User);
        if (trip.OrganizerId != currentUserId)
        {
            TempData["message"] = "You do not have permission to add participants";
            TempData["messageType"] = "alert-danger";
            return RedirectToAction("Show", new { id });
        }

        var newUser = await _userManager.FindByIdAsync(userId);
        if (newUser is null)
        {
            TempData["message"] = "Select a user first";
            TempData["messageType"] = "alert-danger";
            return RedirectToAction("Show", new { id });
        }
        
        if(newUser.Id == trip.OrganizerId || trip.Participants.Any(p=>p.Id==newUser.Id))
        {
            return RedirectToAction("Show", new { id });
        }
      
        trip.Participants.Add(newUser);
        await db.SaveChangesAsync();
        
        return RedirectToAction("Show", new {id});

    }
}



