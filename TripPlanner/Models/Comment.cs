using System.ComponentModel.DataAnnotations;

namespace TripPlanner.Models;
    public class Comment
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Comment cannot be empty")]
        [StringLength(500, ErrorMessage = "The comment cannot have more than 500 characters")]  
        public string Text { get; set; } = string.Empty;

        public DateTime PostedAt { get; set; } = DateTime.Now;

        public int ActivityId { get; set; }
        public virtual Activity? Activity { get; set; }

        public string? UserId { get; set; }
        public virtual ApplicationUser? User { get; set; }

}

