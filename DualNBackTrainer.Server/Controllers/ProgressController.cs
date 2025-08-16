using Microsoft.AspNetCore.Mvc;

namespace DualNBackTrainer.Server.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProgressController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetProgress()
        {
            // Placeholder: return sample progress data
            return Ok(new { Level = 2, Accuracy = 87.5, Sessions = 12 });
        }

        [HttpPost]
        public IActionResult SaveProgress([FromBody] ProgressDto progress)
        {
            // Placeholder: save progress logic
            return Ok(new { Success = true });
        }
    }

    public class ProgressDto
    {
        public int Level { get; set; }
        public double Accuracy { get; set; }
        public int Sessions { get; set; }
    }
}
