using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TripPlanner.Data;
using TripPlanner.Models;

namespace TripPlanner.Controllers;

[Authorize(Roles = "Admin,Member")]
public class ActivitiesController : Controller
{
    private readonly ApplicationDbContext db;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IWebHostEnvironment _env;

    public ActivitiesController(
     ApplicationDbContext context,
     UserManager<ApplicationUser> userManager,
     IWebHostEnvironment env)
    {
        db = context;
        _userManager = userManager;
        _env = env;
    }


    [HttpGet]
    public async Task<IActionResult> New(int tripId)
    {
        var trip = await db.Trips
            .Include(t => t.Participants)
            .FirstOrDefaultAsync(t => t.Id == tripId);

        if (trip is null)
        {
            return NotFound();
        }

        if (!IsTripOrganizer(trip))
        {
            TempData["message"] = "You do not have permission to add activities to this trip";
            TempData["messageType"] = "alert-danger";
            return RedirectToAction("Show", "Trips", new { id = tripId });
        }

        ViewBag.Participants = trip.Participants;
        var activity = new Activity { TripId = tripId };
        return View(activity);
    }

    [HttpPost]
    public async Task<IActionResult> New(Activity activity, IFormFile? mediaFile, string? embedUrl)
    {
        var trip = await db.Trips
            .Include(t => t.Participants)
            .FirstOrDefaultAsync(t => t.Id == activity.TripId);

        if (trip is null)
        {
            return NotFound();
        }

        if (!IsTripOrganizer(trip))
        {
            TempData["message"] = "You do not have permission to add activities to this trip";
            TempData["messageType"] = "alert-danger";
            return RedirectToAction("Show", "Trips", new { id = activity.TripId });
        }

        ViewBag.Participants = trip.Participants;

        if (mediaFile != null && mediaFile.Length > 0)
        {
            var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif", ".mp4", ".mov" };
            var fileExtension = Path.GetExtension(mediaFile.FileName).ToLowerInvariant();

            if (!allowedExtensions.Contains(fileExtension))
            {
                ModelState.AddModelError("MediaPath", "File needs to be an image (jpg, jpeg, png, gif) or a video (mp4, mov).");
                return View(activity);
            }

            if (mediaFile.Length > 10 * 1024 * 1024)
            {
                ModelState.AddModelError("MediaPath", "File has to be smaller than 10 MB.");
                return View(activity);
            }

            var fileName = Guid.NewGuid().ToString() + fileExtension;
            var imagesFolder = Path.Combine(_env.WebRootPath, "images");
            Directory.CreateDirectory(imagesFolder);

            var storagePath = Path.Combine(imagesFolder, fileName);
            var databaseFileName = "/images/" + fileName;

            using (var fileStream = new FileStream(storagePath, FileMode.Create))
            {
                await mediaFile.CopyToAsync(fileStream);
            }

            ModelState.Remove(nameof(activity.MediaPath));
            activity.MediaPath = databaseFileName;
        }
        else if (!string.IsNullOrWhiteSpace(embedUrl))
        {
            if (embedUrl.Contains("youtube.com/watch?v="))
            {
                activity.MediaPath = embedUrl.Replace("youtube.com/watch?v=", "youtube.com/embed/");
            }
            else if (embedUrl.Contains("youtu.be/"))
            {
                var videoId = embedUrl.Split("youtu.be/").Last().Split('?').First();
                activity.MediaPath = $"https://www.youtube.com/embed/{videoId}";
            }
            else
            {
                activity.MediaPath = embedUrl;
            }

            ModelState.Remove(nameof(activity.MediaPath));
        }

        if (activity.EndTime <= activity.StartTime)
        {
            ModelState.AddModelError("EndTime", "The end date must be after the start date");
        }

        if (TryValidateModel(activity) && ModelState.IsValid)
        {
            if (string.IsNullOrEmpty(activity.AssignedUserId))
            {
                activity.AssignedUserId = null;
            }

            db.Activities.Add(activity);
            await db.SaveChangesAsync();
            TempData["message"] = "New activity was created";
            TempData["messageType"] = "alert-success";
            return RedirectToAction("Show", "Trips", new { id = activity.TripId });
        }
        return View(activity);
    }
    [HttpGet]
    public async Task<IActionResult> Show(int id)
    {
        var activity = await db.Activities
        .Include(a => a.Trip)
            .ThenInclude(t => t!.Participants)
        .Include(a => a.AssignedUser)
        .Include(a => a.Comments.OrderBy(c => c.PostedAt))
            .ThenInclude(c => c.User)
        .FirstOrDefaultAsync(a => a.Id == id);

        if (activity is null || activity.Trip is null)
        {
            return NotFound();
        }

        ViewBag.CurrentUserId = _userManager.GetUserId(User);
        ViewBag.IsAdmin = User.IsInRole("Admin");
        ViewBag.CanEdit = IsTripOrganizer(activity.Trip);
        ViewBag.IsAssigned = IsAssignedMember(activity);
        ViewBag.CanComment = IsTripOrganizer(activity.Trip) || activity.Trip.Participants.Any(p => p.Id == _userManager.GetUserId(User));
        return View(activity);

    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var activity = await db.Activities
                       .Include(a => a.Trip)
                           .ThenInclude(t => t!.Participants)
                       .FirstOrDefaultAsync(a => a.Id == id);

        if (activity is null || activity.Trip is null)
        {
            return NotFound();
        }

        bool canEdit = IsTripOrganizer(activity.Trip);
        bool isAssigned = IsAssignedMember(activity);

        if (!canEdit && !isAssigned)
        {
            TempData["message"] = "You don't have permission to edit this activity!";
            TempData["messageType"] = "alert-danger";
            return RedirectToAction("Show", "Trips", new { id = activity.TripId });
        }

        ViewBag.CanEdit = canEdit;
        ViewBag.Participants = activity.Trip.Participants;
        return View(activity);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(int id, Activity reqActivity, IFormFile? mediaFile, string? embedUrl, bool removeMedia = false)
    {
        var activity = await db.Activities
                        .Include(a => a.Trip)
                            .ThenInclude(t => t!.Participants)
                        .FirstOrDefaultAsync(a => a.Id == id);

        if (activity is null || activity.Trip is null)
        {
            return NotFound();
        }

        bool canEdit = IsTripOrganizer(activity.Trip);
        bool isAssigned = IsAssignedMember(activity);

        if (!canEdit && !isAssigned)
        {
            TempData["message"] = "You don't have permission to edit this activity!";
            TempData["messageType"] = "alert-danger";
            return RedirectToAction("Show", "Trips", new { id = activity.TripId });
        }

        if (!canEdit && isAssigned)
        {
            var allowedStatuses = new[] { "To Do", "In Progress", "Done" };
            if (!allowedStatuses.Contains(reqActivity.Status))
            {
                return BadRequest();
            }

            activity.Status = reqActivity.Status;
            await db.SaveChangesAsync();
            TempData["message"] = "Activity status was successfully modified";
            TempData["messageType"] = "alert-success";
            return RedirectToAction("Show", new { id = activity.Id });
        }

        ViewBag.CanEdit = canEdit;
        ViewBag.Participants = activity.Trip.Participants;

        if (removeMedia)
        {
            if (!string.IsNullOrEmpty(activity.MediaPath) && activity.MediaPath.StartsWith("/images/"))
            {
                var oldFilePath = Path.Combine(_env.WebRootPath, activity.MediaPath.TrimStart('/'));
                if (System.IO.File.Exists(oldFilePath))
                {
                    System.IO.File.Delete(oldFilePath);
                }
            }

            activity.MediaPath = null;
        }
        else if (mediaFile != null && mediaFile.Length > 0)
        {
            var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif", ".mp4", ".mov" };
            var fileExtension = Path.GetExtension(mediaFile.FileName).ToLowerInvariant();

            if (!allowedExtensions.Contains(fileExtension))
            {
                ModelState.AddModelError("MediaPath", "File needs to be an image (jpg, jpeg, png, gif) or a video (mp4, mov).");
                return View(activity);
            }

            if (mediaFile.Length > 10 * 1024 * 1024)
            {
                ModelState.AddModelError("MediaPath", "File has to be smaller than 10 MB.");
                return View(activity);
            }

            var fileName = Guid.NewGuid().ToString() + fileExtension;
            var imagesFolder = Path.Combine(_env.WebRootPath, "images");
            Directory.CreateDirectory(imagesFolder);

            var storagePath = Path.Combine(imagesFolder, fileName);
            var databaseFileName = "/images/" + fileName;

            using (var fileStream = new FileStream(storagePath, FileMode.Create))
            {
                await mediaFile.CopyToAsync(fileStream);
            }

            ModelState.Remove(nameof(activity.MediaPath));
            activity.MediaPath = databaseFileName;
        }
        else if (!string.IsNullOrWhiteSpace(embedUrl))
        {
            if (embedUrl.Contains("youtube.com/watch?v="))
            {
                activity.MediaPath = embedUrl.Replace("youtube.com/watch?v=", "youtube.com/embed/");
            }
            else if (embedUrl.Contains("youtu.be/"))
            {
                var videoId = embedUrl.Split("youtu.be/").Last().Split('?').First();
                activity.MediaPath = $"https://www.youtube.com/embed/{videoId}";
            }
            else
            {
                activity.MediaPath = embedUrl;
            }

            ModelState.Remove(nameof(activity.MediaPath));
        }

        if (reqActivity.EndTime <= reqActivity.StartTime)
        {
            ModelState.AddModelError("EndTime", "The end date must be after the start date");
        }

        if (ModelState.IsValid)
        {
            activity.Title = reqActivity.Title;
            activity.Description = reqActivity.Description;
            activity.Status = reqActivity.Status;
            activity.StartTime = reqActivity.StartTime;
            activity.EndTime = reqActivity.EndTime;
            activity.AssignedUserId = string.IsNullOrEmpty(reqActivity.AssignedUserId) ? null : reqActivity.AssignedUserId;

            await db.SaveChangesAsync();
            TempData["message"] = "Activity was successfully modified";
            TempData["messageType"] = "alert-success";
            return RedirectToAction("Show", new { id = activity.Id });
        }

        reqActivity.Id = id;
        reqActivity.TripId = activity.TripId;
        return View(reqActivity);
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        var activity = await db.Activities
            .Include(a => a.Trip)
            .FirstOrDefaultAsync(a => a.Id == id);

        if (activity is null || activity.Trip is null)
        {
            return NotFound();
        }

        int tripId = activity.TripId;

        if (!IsTripOrganizer(activity.Trip) && !User.IsInRole("Admin"))
        {
            TempData["message"] = "You don't have permission to delete this activity!";
            TempData["messageType"] = "alert-danger";
            return RedirectToAction("Show", "Trips", new { id = tripId });
        }

        db.Activities.Remove(activity);
        await db.SaveChangesAsync();
        TempData["message"] = "Activity was deleted";
        TempData["messageType"] = "alert-success";
        return RedirectToAction("Show", "Trips", new { id = tripId });
    }

    [HttpGet]
    public async Task<IActionResult> MyActivities()
    {
        var currentUserId = _userManager.GetUserId(User);

        var myActivities = await db.Activities
            .Include(a => a.Trip)
            .Where(a => a.AssignedUserId == currentUserId)
            .OrderBy(a => a.StartTime)
            .ToListAsync();

        return View(myActivities);
    }

    private bool IsTripOrganizer(Trip? trip)
    {
        var currentUserId = _userManager.GetUserId(User);
        return trip?.OrganizerId == currentUserId;
    }

    private bool IsAssignedMember(Activity activity)
    {
        var currentUserId = _userManager.GetUserId(User);
        return activity.AssignedUserId == currentUserId;
    }

}