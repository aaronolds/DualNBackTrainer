using Microsoft.AspNetCore.Mvc;
using DualNBackTrainer.Server.Repositories;

namespace DualNBackTrainer.Server.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StatisticsController : ControllerBase
    {
        private readonly IStatisticsRepository _statisticsRepository;

        public StatisticsController(IStatisticsRepository statisticsRepository)
        {
            _statisticsRepository = statisticsRepository;
        }

        [HttpGet]
        [HttpGet("{userId:int}")]
        public async Task<IActionResult> GetStatistics(int userId = 1)
        {
            try
            {
                var statistics = await _statisticsRepository.GetByUserIdAsync(userId);
                
                if (statistics == null)
                {
                    // Return default statistics if none exist
                    return Ok(new StatisticsDto 
                    { 
                        TotalSessions = 0, 
                        BestAccuracy = 0.0, 
                        AverageAccuracy = 0.0,
                        HighestLevel = 0,
                        CurrentLevel = 2,
                        TotalPlayTime = TimeSpan.Zero
                    });
                }

                var statisticsDto = new StatisticsDto
                {
                    TotalSessions = statistics.TotalSessions,
                    BestAccuracy = statistics.BestAccuracy,
                    AverageAccuracy = statistics.AverageAccuracy,
                    HighestLevel = statistics.HighestLevel,
                    CurrentLevel = statistics.CurrentLevel,
                    TotalPlayTime = statistics.TotalPlayTime
                };

                return Ok(statisticsDto);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Error = "Failed to retrieve statistics", Details = ex.Message });
            }
        }
    }

    public class StatisticsDto
    {
        public int TotalSessions { get; set; }
        public double BestAccuracy { get; set; }
        public double AverageAccuracy { get; set; }
        public int HighestLevel { get; set; }
        public int CurrentLevel { get; set; }
        public TimeSpan TotalPlayTime { get; set; }
    }
}
