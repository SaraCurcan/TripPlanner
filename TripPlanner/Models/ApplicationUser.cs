using Microsoft.AspNetCore.Identity;

namespace TripPlanner.Models
{
    public class ApplicationUser : IdentityUser
    {
        public virtual ICollection<Comment> Comments { get; set; } = new List<Comment>();

        public virtual ICollection<Activity> Activities { get; set; } = new List<Activity>();
    }
}