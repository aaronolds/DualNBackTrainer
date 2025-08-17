using Microsoft.EntityFrameworkCore;
using DualNBackTrainer.Server.Data;
using DualNBackTrainer.Server.Models;

namespace DualNBackTrainer.Server.Repositories
{
    public class GameSessionRepository : IGameSessionRepository
    {
        private readonly ApplicationDbContext _context;

        public GameSessionRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<GameSession?> GetByIdAsync(int id)
        {
            return await _context.GameSessions.FindAsync(id);
        }

        public async Task<IEnumerable<GameSession>> GetByUserIdAsync(int userId)
        {
            return await _context.GameSessions
                .Where(g => g.UserId == userId)
                .OrderByDescending(g => g.StartedAt)
                .ToListAsync();
        }

        public async Task<IEnumerable<GameSession>> GetByUserIdAsync(int userId, int skip, int take)
        {
            return await _context.GameSessions
                .Where(g => g.UserId == userId)
                .OrderByDescending(g => g.StartedAt)
                .Skip(skip)
                .Take(take)
                .ToListAsync();
        }

        public async Task<IEnumerable<GameSession>> GetRecentByUserIdAsync(int userId, int count = 10)
        {
            return await _context.GameSessions
                .Where(g => g.UserId == userId)
                .OrderByDescending(g => g.StartedAt)
                .Take(count)
                .ToListAsync();
        }

        public async Task<GameSession> CreateAsync(GameSession gameSession)
        {
            _context.GameSessions.Add(gameSession);
            await _context.SaveChangesAsync();
            return gameSession;
        }

        public async Task<GameSession> UpdateAsync(GameSession gameSession)
        {
            _context.Entry(gameSession).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return gameSession;
        }

        public async Task DeleteAsync(int id)
        {
            var gameSession = await _context.GameSessions.FindAsync(id);
            if (gameSession != null)
            {
                _context.GameSessions.Remove(gameSession);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<int> GetTotalSessionsCountAsync(int userId)
        {
            return await _context.GameSessions
                .CountAsync(g => g.UserId == userId);
        }

        public async Task<double?> GetBestAccuracyAsync(int userId)
        {
            return await _context.GameSessions
                .Where(g => g.UserId == userId)
                .MaxAsync(g => (double?)g.AccuracyPercentage);
        }

        public async Task<double?> GetAverageAccuracyAsync(int userId)
        {
            return await _context.GameSessions
                .Where(g => g.UserId == userId)
                .AverageAsync(g => (double?)g.AccuracyPercentage);
        }

        public async Task<TimeSpan> GetTotalPlayTimeAsync(int userId)
        {
            var sessions = await _context.GameSessions
                .Where(g => g.UserId == userId)
                .Select(g => g.Duration)
                .ToListAsync();

            return sessions.Aggregate(TimeSpan.Zero, (total, duration) => total + duration);
        }
    }
}