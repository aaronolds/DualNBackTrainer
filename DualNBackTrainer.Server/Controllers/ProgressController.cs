using Microsoft.AspNetCore.Mvc;
using DualNBackTrainer.Server.Repositories;
using DualNBackTrainer.Server.Models;

namespace DualNBackTrainer.Server.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProgressController : ControllerBase
    {
        private readonly IGameSessionRepository _gameSessionRepository;
        private readonly IStatisticsRepository _statisticsRepository;
        private readonly IUserRepository _userRepository;

        public ProgressController(
            IGameSessionRepository gameSessionRepository, 
            IStatisticsRepository statisticsRepository,
            IUserRepository userRepository)
        {
            _gameSessionRepository = gameSessionRepository;
            _statisticsRepository = statisticsRepository;
            _userRepository = userRepository;
        }

        [HttpGet]
        [HttpGet("{userId:int}")]
        public async Task<IActionResult> GetProgress(int userId = 1)
        {
            try
            {
                var statistics = await _statisticsRepository.GetByUserIdAsync(userId);
                
                if (statistics == null)
                {
                    // Return default progress if no statistics exist
                    return Ok(new ProgressDto 
                    { 
                        Level = 2, 
                        Accuracy = 0.0, 
                        Sessions = 0 
                    });
                }

                var progressDto = new ProgressDto
                {
                    Level = statistics.CurrentLevel,
                    Accuracy = statistics.AverageAccuracy,
                    Sessions = statistics.TotalSessions
                };

                return Ok(progressDto);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Error = "Failed to retrieve progress", Details = ex.Message });
            }
        }

        [HttpPost]
        [HttpPost("{userId:int}")]
        public async Task<IActionResult> SaveProgress([FromBody] GameSessionDto sessionDto, int userId = 1)
        {
            try
            {
                // Ensure user exists
                if (!await _userRepository.ExistsAsync(userId))
                {
                    return NotFound(new { Error = "User not found" });
                }

                var gameSession = new GameSession
                {
                    UserId = userId,
                    NBackLevel = sessionDto.NBackLevel,
                    SequenceLength = sessionDto.SequenceLength,
                    AudioEnabled = sessionDto.AudioEnabled,
                    VisualEnabled = sessionDto.VisualEnabled,
                    SpatialEnabled = sessionDto.SpatialEnabled,
                    AccuracyPercentage = sessionDto.AccuracyPercentage,
                    CorrectResponses = sessionDto.CorrectResponses,
                    TotalResponses = sessionDto.TotalResponses,
                    Duration = sessionDto.Duration,
                    StartedAt = sessionDto.StartedAt,
                    CompletedAt = sessionDto.CompletedAt
                };

                await _gameSessionRepository.CreateAsync(gameSession);
                
                // Recalculate statistics after adding new session
                await _statisticsRepository.RecalculateStatisticsAsync(userId);

                return Ok(new { Success = true });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Error = "Failed to save progress", Details = ex.Message });
            }
        }
    }

    public class ProgressDto
    {
        public int Level { get; set; }
        public double Accuracy { get; set; }
        public int Sessions { get; set; }
    }

    public class GameSessionDto
    {
        public int NBackLevel { get; set; }
        public int SequenceLength { get; set; }
        public bool AudioEnabled { get; set; }
        public bool VisualEnabled { get; set; }
        public bool SpatialEnabled { get; set; }
        public double AccuracyPercentage { get; set; }
        public int CorrectResponses { get; set; }
        public int TotalResponses { get; set; }
        public TimeSpan Duration { get; set; }
        public DateTime StartedAt { get; set; }
        public DateTime CompletedAt { get; set; }
    }
}
