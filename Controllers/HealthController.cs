using Microsoft.AspNetCore.Mvc;

namespace inventory_service.Controllers
{
    [ApiController]
    [Route("api/health")]
    public class HealthController : ControllerBase
    {
        [HttpGet]
        public IActionResult Get()
        {
            return Ok(new
            {
                status = "UP",
                service = "inventory_service"
            });
        }
    }
}
