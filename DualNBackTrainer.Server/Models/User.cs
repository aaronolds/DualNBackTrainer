using System.ComponentModel.DataAnnotations;

namespace DualNBackTrainer.Server.Models
{
    public class User
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Username { get; set; } = string.Empty;

        [MaxLength(200)]
        public string? Email { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime LastLoginAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        public UserSettings Settings { get; set; } = new();
        public ICollection<GameSession> GameSessions { get; set; } = new List<GameSession>();
    }
}