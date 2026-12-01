using System.ComponentModel.DataAnnotations;
using TripPlanner.Validations;

namespace TripPlanner.Models;
public class Activity
{
    [Key]
    public int Id { get; set; }
    [Required(ErrorMessage = "The title is required")]
    [StringLength(100, ErrorMessage = "The title cannot have more than 100 characters")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "The description is required")]
    [StringLength(1000, ErrorMessage = "The description cannot have more than 1000 characters")]
    public string Description { get; set; } = string.Empty;


    [Required(ErrorMessage = "The status is required")]
    public string Status { get; set; } = "To Do";

    [Required(ErrorMessage = "The start time is required")]
    public DateTime? StartTime { get; set; }

    [Required(ErrorMessage = "The end time is required")]
    public DateTime? EndTime { get; set; }

    [Required(ErrorMessage = "The media type is required")]
    public string MediaType { get; set; } = "Image";
    public string? MediaPath { get; set; }

    public int TripId { get; set; }
    public virtual Trip? Trip { get; set; }

    public string? AssignedUserId { get; set; }
    public virtual ApplicationUser? AssignedUser { get; set; }
    public virtual ICollection<Comment> Comments { get; set; } = new List<Comment>();

}
