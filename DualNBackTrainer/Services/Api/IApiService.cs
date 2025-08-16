using DualNBackTrainer.Models;

namespace DualNBackTrainer.Services.Api
{
    public interface IApiService
    {
        Task<bool> IsAvailableAsync();
        Task<ProgressData?> GetProgressAsync();
        Task<bool> SaveProgressAsync(ProgressData progress);
        Task<GameSettings?> GetSettingsAsync();
        Task<bool> SaveSettingsAsync(GameSettings settings);
        Task<StatisticsData?> GetStatisticsAsync();
    }

    public class ProgressData
    {
        public int Level { get; set; }
        public double Accuracy { get; set; }
        public int Sessions { get; set; }
    }

    public class StatisticsData
    {
        public int TotalSessions { get; set; }
        public double BestAccuracy { get; set; }
        public double AverageLevel { get; set; }
    }
}