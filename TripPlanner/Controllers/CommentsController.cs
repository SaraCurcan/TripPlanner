using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using TripPlanner.Data;
using TripPlanner.Models;

namespace TripPlanner.Controllers
{
    [Authorize(Roles = "Admin,Member")]
    public class CommentsController : Controller
    {
        private readonly ApplicationDbContext db;
        private readonly UserManager<ApplicationUser> _userManager;

        public CommentsController(
         ApplicationDbContext context,
         UserManager<ApplicationUser> userManager)
        {
            db = context;
            _userManager = userManager;
        }

        [HttpGet]
        public async Task<IActionResult> New(int activityId)
        {
            var activity = await db.Activities
                .Include(a=>a.Trip)
                    .ThenInclude(a=>a!.Participants)
                .FirstOrDefaultAsync(a=>a.Id==activityId);

            if(activity is null || activity.Trip is null)
            {
                return NotFound();
            }

            if (!isParticipantOrOrganizer(activity.Trip))
            {
                TempData["message"] = "You can only comment on activities from your trips.";
                TempData["messageType"] = "alert-danger";
                return RedirectToAction("Show", "Activities", new { id = activityId });
            }

            var comment = new Comment { ActivityId = activityId };
            return View(comment);
        }

        [HttpPost]
        public async Task<IActionResult> New(Comment comment)
        {
            var activity = await db.Activities
                .Include(a => a.Trip)
                    .ThenInclude(a => a!.Participants)
                .FirstOrDefaultAsync(a => a.Id == comment.ActivityId);

            if (activity is null || activity.Trip is null)
            {
                return NotFound();
            }

            if (!isParticipantOrOrganizer(activity.Trip))
            {
                TempData["message"] = "You can only comment on activities from your trips.";
                TempData["messageType"] = "alert-danger";
                return RedirectToAction("Show", "Activities", new { id = comment.ActivityId });
            }

            comment.UserId = _userManager.GetUserId(User);
            comment.PostedAt = DateTime.Now;

            if (string.IsNullOrWhiteSpace(comment.Text))
            {
                ModelState.AddModelError("Text", "The comment's text cannot be empty.");
            }

            if (TryValidateModel(comment) && ModelState.IsValid)
            {

                db.Comments.Add(comment);
                await db.SaveChangesAsync();
                TempData["message"] = "New comment was created";
                TempData["messageType"] = "alert-success";
                return RedirectToAction("Show", "Activities", new { id = comment.ActivityId });
            }
            return View(comment);
        }


        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var comment = await db.Comments
                        .Include(c => c.Activity)
                            .ThenInclude(a => a.Trip)
                                .ThenInclude(t => t!.Participants)
                        .FirstOrDefaultAsync(c => c.Id == id);

            if(comment is null || comment.Activity is null || comment.Activity.Trip is null)
            {
                return NotFound();
            }

            bool canEdit = (isParticipantOrOrganizer(comment.Activity.Trip) && comment.UserId == _userManager.GetUserId(User));
            if (!canEdit)
            {
                TempData["message"] = "You don't have permission to edit this comment!";
                TempData["messageType"] = "alert-danger";
                return RedirectToAction("Show", "Activities", new { id = comment.ActivityId });
            }
            return View(comment);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, Comment reqComment)
        {
            var comment = await db.Comments
                .Include(c => c.Activity)
                    .ThenInclude(a => a.Trip)
                        .ThenInclude(t => t!.Participants)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (comment is null || comment.Activity is null || comment.Activity.Trip is null)
            {
                return NotFound();
            }

            bool canEdit = (isParticipantOrOrganizer(comment.Activity.Trip) && comment.UserId == _userManager.GetUserId(User));
            if (!canEdit)
            {
                TempData["message"] = "You don't have permission to edit this comment!";
                TempData["messageType"] = "alert-danger";
                return RedirectToAction("Show", "Activities", new { id = comment.ActivityId });
            }

            if (string.IsNullOrWhiteSpace(reqComment.Text))
            {
                ModelState.AddModelError("Text", "The comment's text cannot be empty.");
            }

            if (ModelState.IsValid)
            {
                comment.Text = reqComment.Text;
                comment.PostedAt = DateTime.Now;

                await db.SaveChangesAsync();
                TempData["message"] = "Comment was successfully modified";
                TempData["messageType"] = "alert-success";
                return RedirectToAction("Show","Activities", new { id = comment.ActivityId });

            }

            reqComment.Id = id;
            reqComment.ActivityId = comment.ActivityId;
            return View(reqComment);

        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var comment = await db.Comments
                    .Include(c => c.Activity)
                        .ThenInclude(a => a.Trip)
                            .ThenInclude(t => t!.Participants)
                    .FirstOrDefaultAsync(c => c.Id == id);


            if (comment is null || comment.Activity is null || comment.Activity.Trip is null)
            {
                return NotFound();
            }

            bool canEdit = (isParticipantOrOrganizer(comment.Activity.Trip) && comment.UserId == _userManager.GetUserId(User));

            if (!canEdit)
            {
                TempData["message"] = "You don't have permission to delete this comment!";
                TempData["messageType"] = "alert-danger";
                return RedirectToAction("Show", "Activities", new { id = comment.ActivityId });
            }

            db.Comments.Remove(comment);
            await db.SaveChangesAsync();
            TempData["message"] = "Comment was deleted";
            TempData["messageType"] = "alert-success";
            return RedirectToAction("Show", "Activities", new { id = comment.ActivityId });

        }


        private bool isParticipantOrOrganizer(Trip trip)
        {
            var currentUserId = _userManager.GetUserId(User);
            return trip.OrganizerId == currentUserId || trip.Participants.Any(p => p.Id == currentUserId);
        }


    }
}
