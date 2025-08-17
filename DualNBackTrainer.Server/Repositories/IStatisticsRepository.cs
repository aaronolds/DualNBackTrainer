using DualNBackTrainer.Server.Models;

namespace DualNBackTrainer.Server.Repositories
{
    public interface IStatisticsRepository
    {
        Task<Statistics?> GetByUserIdAsync(int userId);
        Task<Statistics> CreateAsync(Statistics statistics);
        Task<Statistics> UpdateAsync(Statistics statistics);
        Task DeleteByUserIdAsync(int userId);
        Task<bool> ExistsForUserAsync(int userId);
        Task RecalculateStatisticsAsync(int userId);
    }
}