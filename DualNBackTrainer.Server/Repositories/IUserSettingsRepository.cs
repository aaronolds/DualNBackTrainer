using DualNBackTrainer.Server.Models;

namespace DualNBackTrainer.Server.Repositories
{
    public interface IUserSettingsRepository
    {
        Task<UserSettings?> GetByUserIdAsync(int userId);
        Task<UserSettings> CreateAsync(UserSettings settings);
        Task<UserSettings> UpdateAsync(UserSettings settings);
        Task DeleteByUserIdAsync(int userId);
        Task<bool> ExistsForUserAsync(int userId);
    }
}