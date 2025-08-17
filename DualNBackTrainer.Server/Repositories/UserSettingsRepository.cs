using Microsoft.EntityFrameworkCore;
using DualNBackTrainer.Server.Data;
using DualNBackTrainer.Server.Models;

namespace DualNBackTrainer.Server.Repositories
{
    public class UserSettingsRepository : IUserSettingsRepository
    {
        private readonly ApplicationDbContext _context;

        public UserSettingsRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<UserSettings?> GetByUserIdAsync(int userId)
        {
            return await _context.UserSettings
                .FirstOrDefaultAsync(s => s.UserId == userId);
        }

        public async Task<UserSettings> CreateAsync(UserSettings settings)
        {
            settings.UpdatedAt = DateTime.UtcNow;
            _context.UserSettings.Add(settings);
            await _context.SaveChangesAsync();
            return settings;
        }

        public async Task<UserSettings> UpdateAsync(UserSettings settings)
        {
            settings.UpdatedAt = DateTime.UtcNow;
            _context.Entry(settings).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return settings;
        }

        public async Task DeleteByUserIdAsync(int userId)
        {
            var settings = await _context.UserSettings.FirstOrDefaultAsync(s => s.UserId == userId);
            if (settings != null)
            {
                _context.UserSettings.Remove(settings);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<bool> ExistsForUserAsync(int userId)
        {
            return await _context.UserSettings.AnyAsync(s => s.UserId == userId);
        }
    }
}