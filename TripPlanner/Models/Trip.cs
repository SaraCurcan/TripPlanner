using TripPlanner.Validations;
using System.ComponentModel.DataAnnotations;

namespace TripPlanner.Models;

    public class Trip
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "The title is required")]
        [StringLength(100, ErrorMessage="Title maximum length is 100 characters")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "The destination is required")]
        [StringLength(100, ErrorMessage = "The destination cannot have more than 100 characters")]
        public string Destination { get; set; } = string.Empty;

        [Required(ErrorMessage = "The description is required")]
        [StringLength(1000, ErrorMessage = "The description cannot have more than 1000 characters")]
        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage= "The start date is required")]
        [FutureDateValidations(ErrorMessage = "The trip cannot start in the past")]
        public DateTime? StartDate { get; set; }
        [Required(ErrorMessage = "The end date is required")]
        public DateTime? EndDate { get; set; }
        public string? OrganizerId { get; set; }

        public virtual ApplicationUser? Organizer { get; set; }
        public virtual ICollection<ApplicationUser> Participants { get; set; } = new List<ApplicationUser>();
        public virtual ICollection<Activity> Activities { get; set; } = new List<Activity>();

    }

