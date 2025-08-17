using System.ComponentModel.DataAnnotations;

namespace DualNBackTrainer.Server.Models
{
    public class UserSettings
    {
        [Key]
        public int Id { get; set; }

        public int UserId { get; set; }

        public int NBackLevel { get; set; } = 2;

        public int SequenceLength { get; set; } = 20;

        public bool AudioEnabled { get; set; } = true;

        public bool VisualEnabled { get; set; } = true;

        public bool SpatialEnabled { get; set; } = false;

        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        // Navigation property
        public User User { get; set; } = null!;
    }
}