using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TripPlanner.Models;
using TripPlanner.Data;


namespace TripPlanner.Controllers;
    public class TripsController : Controller
    {
    private readonly ApplicationDbContext db;

        public TripsController(ApplicationDbContext context)
        {
            db = context;
        }

    [HttpGet]
        public async Task<IActionResult> Index()
    {
        if (TempData.ContainsKey("message"))
        {
            ViewBag.Message = TempData["message"];
        }

        var trips = await (from trip in db.Trips.Include(t=>t.Organizer)
                           orderby trip.StartDate
                           select trip).ToListAsync();

        ViewBag.Trips= trips;
        return View();
    }


    [HttpGet]
    public async Task<IActionResult> Show (int id)
    {
        Trip? trip = await db.Trips
            .Include(t=>t.Participants)
            .Include(t=>t.Activities)
                .ThenInclude(a=>a.AssignedUser)
            .FirstOrDefaultAsync(t=>t.Id==id);
        if(trip is null)
        {
            return NotFound();
        }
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
        if(trip is null)
        {
            return NotFound();
        }
        db.Trips.Remove(trip);
        await db.SaveChangesAsync();
        TempData["message"] = "Trip was deleted";
        return RedirectToAction("Index");
    }


    }



