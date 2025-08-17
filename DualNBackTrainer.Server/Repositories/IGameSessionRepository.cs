using DualNBackTrainer.Server.Models;

namespace DualNBackTrainer.Server.Repositories
{
    public interface IGameSessionRepository
    {
        Task<GameSession?> GetByIdAsync(int id);
        Task<IEnumerable<GameSession>> GetByUserIdAsync(int userId);
        Task<IEnumerable<GameSession>> GetByUserIdAsync(int userId, int skip, int take);
        Task<IEnumerable<GameSession>> GetRecentByUserIdAsync(int userId, int count = 10);
        Task<GameSession> CreateAsync(GameSession gameSession);
        Task<GameSession> UpdateAsync(GameSession gameSession);
        Task DeleteAsync(int id);
        Task<int> GetTotalSessionsCountAsync(int userId);
        Task<double?> GetBestAccuracyAsync(int userId);
        Task<double?> GetAverageAccuracyAsync(int userId);
        Task<TimeSpan> GetTotalPlayTimeAsync(int userId);
    }
}