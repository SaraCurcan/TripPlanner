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

       
    }

