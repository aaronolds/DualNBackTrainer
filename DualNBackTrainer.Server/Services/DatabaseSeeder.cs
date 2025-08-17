using DualNBackTrainer.Server.Data;
using DualNBackTrainer.Server.Models;
using Microsoft.EntityFrameworkCore;

namespace DualNBackTrainer.Server.Services
{
    public class DatabaseSeeder
    {
        private readonly ApplicationDbContext _context;

        public DatabaseSeeder(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task SeedAsync()
        {
            // Ensure database is created
            await _context.Database.EnsureCreatedAsync();

            // Seed default user if none exist
            if (!await _context.Users.AnyAsync())
            {
                var defaultUser = new User
                {
                    Username = "DefaultUser",
                    Email = "user@dualnback.com",
                    CreatedAt = DateTime.UtcNow,
                    LastLoginAt = DateTime.UtcNow
                };

                _context.Users.Add(defaultUser);
                await _context.SaveChangesAsync();

                // Create default settings for the user
                var defaultSettings = new UserSettings
                {
                    UserId = defaultUser.Id,
                    NBackLevel = 2,
                    SequenceLength = 20,
                    AudioEnabled = true,
                    VisualEnabled = true,
                    SpatialEnabled = false,
                    UpdatedAt = DateTime.UtcNow
                };

                _context.UserSettings.Add(defaultSettings);

                // Create initial statistics record
                var initialStatistics = new Statistics
                {
                    UserId = defaultUser.Id,
                    TotalSessions = 0,
                    BestAccuracy = 0.0,
                    AverageAccuracy = 0.0,
                    HighestLevel = 0,
                    CurrentLevel = 2,
                    TotalPlayTime = TimeSpan.Zero,
                    LastCalculatedAt = DateTime.UtcNow
                };

                _context.Statistics.Add(initialStatistics);
                await _context.SaveChangesAsync();
            }
        }
    }
}