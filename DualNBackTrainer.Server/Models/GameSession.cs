using System.ComponentModel.DataAnnotations;

namespace DualNBackTrainer.Server.Models
{
    public class GameSession
    {
        [Key]
        public int Id { get; set; }

        public int UserId { get; set; }

        public int NBackLevel { get; set; }

        public int SequenceLength { get; set; }

        public bool AudioEnabled { get; set; }

        public bool VisualEnabled { get; set; }

        public bool SpatialEnabled { get; set; }

        public double AccuracyPercentage { get; set; }

        public int CorrectResponses { get; set; }

        public int TotalResponses { get; set; }

        public TimeSpan Duration { get; set; }

        public DateTime StartedAt { get; set; } = DateTime.UtcNow;

        public DateTime CompletedAt { get; set; }

        // Navigation property
        public User User { get; set; } = null!;
    }
}