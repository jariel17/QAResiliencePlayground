using Microsoft.AspNetCore.Mvc;

namespace ExternalServiceSimulator.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ServiceController : ControllerBase
    {
        private static readonly Random _random = new();

        [HttpGet("ping")]
        public IActionResult Ping()
        {
            return Ok(new { message = "pong", timestamp = DateTime.UtcNow });
        }

        [HttpGet("process")]
        public IActionResult ProcessPayment()
        {
            // Simulate random delays & failures
            int delay = _random.Next(100, 2000); // 0.1s – 2s
            Thread.Sleep(delay);

            if (_random.NextDouble() < 0.2) // 20% chance of failure
            {
                return StatusCode(503, new { error = "Service Unavailable", delay });
            }

            return Ok(new { status = "success", delay });
        }

        [HttpGet("heavy-load")]
        public IActionResult HeavyLoad()
        {
            // Always slow to simulate bottleneck
            Thread.Sleep(5000); // 5 seconds
            return Ok(new { status = "completed", load = "heavy" });
        }
    }
}