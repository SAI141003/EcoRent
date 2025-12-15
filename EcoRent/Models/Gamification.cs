using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EcoRent.Models
{
    public class UserPoints
    {
        [Key]
        public int Id { get; set; }

        [ForeignKey("User")]
        public string UserId { get; set; } = string.Empty;

        public int Points { get; set; }
        public string Reason { get; set; } = string.Empty;
        public DateTime EarnedAt { get; set; } = DateTime.UtcNow;

        public ApplicationUser? User { get; set; }
    }

    public class Badge
    {
        [Key]
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int PointsRequired { get; set; }

        public ICollection<UserBadge>? UserBadges { get; set; }
    }

    public class UserBadge
    {
        [Key]
        public int Id { get; set; }

        [ForeignKey("User")]
        public string UserId { get; set; } = string.Empty;

        [ForeignKey("Badge")]
        public int BadgeId { get; set; }

        public DateTime EarnedAt { get; set; } = DateTime.UtcNow;

        public ApplicationUser? User { get; set; }
        public Badge? Badge { get; set; }
    }
}
