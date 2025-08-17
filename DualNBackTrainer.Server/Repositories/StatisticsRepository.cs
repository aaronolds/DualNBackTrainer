using Microsoft.EntityFrameworkCore;
using DualNBackTrainer.Server.Data;
using DualNBackTrainer.Server.Models;

namespace DualNBackTrainer.Server.Repositories
{
    public class StatisticsRepository : IStatisticsRepository
    {
        private readonly ApplicationDbContext _context;
        private readonly IGameSessionRepository _gameSessionRepository;

        public StatisticsRepository(ApplicationDbContext context, IGameSessionRepository gameSessionRepository)
        {
            _context = context;
            _gameSessionRepository = gameSessionRepository;
        }

        public async Task<Statistics?> GetByUserIdAsync(int userId)
        {
            return await _context.Statistics
                .FirstOrDefaultAsync(s => s.UserId == userId);
        }

        public async Task<Statistics> CreateAsync(Statistics statistics)
        {
            statistics.LastCalculatedAt = DateTime.UtcNow;
            _context.Statistics.Add(statistics);
            await _context.SaveChangesAsync();
            return statistics;
        }

        public async Task<Statistics> UpdateAsync(Statistics statistics)
        {
            statistics.LastCalculatedAt = DateTime.UtcNow;
            _context.Entry(statistics).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return statistics;
        }

        public async Task DeleteByUserIdAsync(int userId)
        {
            var statistics = await _context.Statistics.FirstOrDefaultAsync(s => s.UserId == userId);
            if (statistics != null)
            {
                _context.Statistics.Remove(statistics);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<bool> ExistsForUserAsync(int userId)
        {
            return await _context.Statistics.AnyAsync(s => s.UserId == userId);
        }

        public async Task RecalculateStatisticsAsync(int userId)
        {
            var statistics = await GetByUserIdAsync(userId);
            
            // Get aggregated data from game sessions
            var totalSessions = await _gameSessionRepository.GetTotalSessionsCountAsync(userId);
            var bestAccuracy = await _gameSessionRepository.GetBestAccuracyAsync(userId) ?? 0.0;
            var averageAccuracy = await _gameSessionRepository.GetAverageAccuracyAsync(userId) ?? 0.0;
            var totalPlayTime = await _gameSessionRepository.GetTotalPlayTimeAsync(userId);
            
            // Get the highest level achieved
            var highestLevel = await _context.GameSessions
                .Where(g => g.UserId == userId)
                .MaxAsync(g => (int?)g.NBackLevel) ?? 0;

            // Get the most recent level as current level
            var currentLevel = await _context.GameSessions
                .Where(g => g.UserId == userId)
                .OrderByDescending(g => g.StartedAt)
                .Select(g => (int?)g.NBackLevel)
                .FirstOrDefaultAsync() ?? 2; // Default to 2 if no sessions

            if (statistics == null)
            {
                // Create new statistics record
                statistics = new Statistics
                {
                    UserId = userId,
                    TotalSessions = totalSessions,
                    BestAccuracy = bestAccuracy,
                    AverageAccuracy = averageAccuracy,
                    HighestLevel = highestLevel,
                    CurrentLevel = currentLevel,
                    TotalPlayTime = totalPlayTime,
                    LastCalculatedAt = DateTime.UtcNow
                };
                await CreateAsync(statistics);
            }
            else
            {
                // Update existing statistics
                statistics.TotalSessions = totalSessions;
                statistics.BestAccuracy = bestAccuracy;
                statistics.AverageAccuracy = averageAccuracy;
                statistics.HighestLevel = highestLevel;
                statistics.CurrentLevel = currentLevel;
                statistics.TotalPlayTime = totalPlayTime;
                await UpdateAsync(statistics);
            }
        }
    }
}