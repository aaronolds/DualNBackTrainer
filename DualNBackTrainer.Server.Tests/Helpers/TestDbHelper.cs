using Microsoft.EntityFrameworkCore;
using DualNBackTrainer.Server.Data;
using DualNBackTrainer.Server.Repositories;

namespace DualNBackTrainer.Server.Tests.Helpers
{
    public class TestDbHelper
    {
        public static ApplicationDbContext CreateInMemoryContext(string databaseName = "")
        {
            if (string.IsNullOrEmpty(databaseName))
            {
                databaseName = Guid.NewGuid().ToString();
            }

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName)
                .Options;

            return new ApplicationDbContext(options);
        }

        public static (ApplicationDbContext context, IUserRepository userRepo, IUserSettingsRepository settingsRepo) CreateTestRepositories(string? databaseName = null)
        {
            var context = CreateInMemoryContext(databaseName ?? Guid.NewGuid().ToString());
            var userRepo = new UserRepository(context);
            var settingsRepo = new UserSettingsRepository(context);
            
            return (context, userRepo, settingsRepo);
        }

        public static async Task SeedTestDataAsync(ApplicationDbContext context)
        {
            var testUser = new DualNBackTrainer.Server.Models.User
            {
                Id = 1,
                Username = "TestUser",
                Email = "test@example.com",
                CreatedAt = DateTime.UtcNow,
                LastLoginAt = DateTime.UtcNow
            };

            context.Users.Add(testUser);
            await context.SaveChangesAsync();

            var testSettings = new DualNBackTrainer.Server.Models.UserSettings
            {
                UserId = 1,
                NBackLevel = 2,
                SequenceLength = 20,
                AudioEnabled = true,
                VisualEnabled = true,
                SpatialEnabled = false,
                UpdatedAt = DateTime.UtcNow
            };

            context.UserSettings.Add(testSettings);
            await context.SaveChangesAsync();
        }
    }
}