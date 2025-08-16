using Microsoft.AspNetCore.Mvc;

namespace DualNBackTrainer.Server.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StatisticsController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetStatistics()
        {
            // Placeholder: return sample statistics
            return Ok(new { TotalSessions = 50, BestAccuracy = 98.2, AverageLevel = 3 });
        }
    }
}
