using System.ComponentModel.DataAnnotations;
using TripPlanner.Validations;

namespace TripPlanner.Models;
public class Activity
{
    [Key]
    public int Id { get; set; }
    [Required(ErrorMessage = "Title is required")]
    [StringLength(100, ErrorMessage = "The title cannot have more than 100 characters")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Description is required")]
    [StringLength(1000, ErrorMessage = "The description cannot have more than 1000 characters")]
    public string Description { get; set; } = string.Empty;


    [Required(ErrorMessage = "Status is required")]
    public string Status { get; set; } = "To Do";

    [Required(ErrorMessage = "Start time is required")]
    public DateTime? StartTime { get; set; }

    [Required(ErrorMessage = "End time is required")]
    public DateTime? EndTime { get; set; }

    [Required(ErrorMessage = "Media type is required")]
    public string MediaType { get; set; } = "Image";
    public string? MediaPath { get; set; }

    public int TripId { get; set; }
    public virtual Trip? Trip { get; set; }

    public string? AssignedUserId { get; set; }
    public virtual ApplicationUser? AssignedUser { get; set; }
    public virtual ICollection<Comment> Comments { get; set; } = new List<Comment>();

}
