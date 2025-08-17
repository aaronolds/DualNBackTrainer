using System.ComponentModel.DataAnnotations;

namespace DualNBackTrainer.Server.Models
{
    public class Statistics
    {
        [Key]
        public int Id { get; set; }

        public int UserId { get; set; }

        public int TotalSessions { get; set; } = 0;

        public double BestAccuracy { get; set; } = 0.0;

        public double AverageAccuracy { get; set; } = 0.0;

        public int HighestLevel { get; set; } = 0;

        public int CurrentLevel { get; set; } = 2;

        public TimeSpan TotalPlayTime { get; set; } = TimeSpan.Zero;

        public DateTime LastCalculatedAt { get; set; } = DateTime.UtcNow;

        // Navigation property
        public User User { get; set; } = null!;
    }
}