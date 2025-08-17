using Microsoft.AspNetCore.Mvc;
using DualNBackTrainer.Server.Repositories;
using DualNBackTrainer.Server.Models;

namespace DualNBackTrainer.Server.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SettingsController : ControllerBase
    {
        private readonly IUserSettingsRepository _settingsRepository;
        private readonly IUserRepository _userRepository;

        public SettingsController(IUserSettingsRepository settingsRepository, IUserRepository userRepository)
        {
            _settingsRepository = settingsRepository;
            _userRepository = userRepository;
        }

        [HttpGet]
        [HttpGet("{userId:int}")]
        public async Task<IActionResult> GetSettings(int userId = 1) // Default user for now
        {
            try
            {
                var settings = await _settingsRepository.GetByUserIdAsync(userId);
                
                if (settings == null)
                {
                    // Return default settings if none exist
                    return Ok(new SettingsDto 
                    { 
                        NBackLevel = 2, 
                        SequenceLength = 20, 
                        AudioEnabled = true, 
                        VisualEnabled = true,
                        SpatialEnabled = false 
                    });
                }

                var settingsDto = new SettingsDto
                {
                    NBackLevel = settings.NBackLevel,
                    SequenceLength = settings.SequenceLength,
                    AudioEnabled = settings.AudioEnabled,
                    VisualEnabled = settings.VisualEnabled,
                    SpatialEnabled = settings.SpatialEnabled
                };

                return Ok(settingsDto);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Error = "Failed to retrieve settings", Details = ex.Message });
            }
        }

        [HttpPost]
        [HttpPost("{userId:int}")]
        public async Task<IActionResult> SaveSettings([FromBody] SettingsDto settingsDto, int userId = 1)
        {
            try
            {
                // Ensure user exists
                if (!await _userRepository.ExistsAsync(userId))
                {
                    return NotFound(new { Error = "User not found" });
                }

                var existingSettings = await _settingsRepository.GetByUserIdAsync(userId);
                
                if (existingSettings == null)
                {
                    // Create new settings
                    var newSettings = new UserSettings
                    {
                        UserId = userId,
                        NBackLevel = settingsDto.NBackLevel,
                        SequenceLength = settingsDto.SequenceLength,
                        AudioEnabled = settingsDto.AudioEnabled,
                        VisualEnabled = settingsDto.VisualEnabled,
                        SpatialEnabled = settingsDto.SpatialEnabled
                    };
                    
                    await _settingsRepository.CreateAsync(newSettings);
                }
                else
                {
                    // Update existing settings
                    existingSettings.NBackLevel = settingsDto.NBackLevel;
                    existingSettings.SequenceLength = settingsDto.SequenceLength;
                    existingSettings.AudioEnabled = settingsDto.AudioEnabled;
                    existingSettings.VisualEnabled = settingsDto.VisualEnabled;
                    existingSettings.SpatialEnabled = settingsDto.SpatialEnabled;
                    
                    await _settingsRepository.UpdateAsync(existingSettings);
                }

                return Ok(new { Success = true });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Error = "Failed to save settings", Details = ex.Message });
            }
        }
    }

    public class SettingsDto
    {
        public int NBackLevel { get; set; }
        public int SequenceLength { get; set; }
        public bool AudioEnabled { get; set; }
        public bool VisualEnabled { get; set; }
        public bool SpatialEnabled { get; set; }
    }
}
