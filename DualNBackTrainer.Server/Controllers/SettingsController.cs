using Microsoft.AspNetCore.Mvc;

namespace DualNBackTrainer.Server.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SettingsController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetSettings()
        {
            // Placeholder: return sample settings
            return Ok(new { NBackLevel = 2, SequenceLength = 20, AudioEnabled = true, VisualEnabled = true });
        }

        [HttpPost]
        public IActionResult SaveSettings([FromBody] SettingsDto settings)
        {
            // Placeholder: save settings logic
            return Ok(new { Success = true });
        }
    }

    public class SettingsDto
    {
        public int NBackLevel { get; set; }
        public int SequenceLength { get; set; }
        public bool AudioEnabled { get; set; }
        public bool VisualEnabled { get; set; }
    }
}
