using Microsoft.AspNetCore.Mvc;

namespace TechHive.UserManagementApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class HealthController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetHealth()
        {
            return Ok(new
            {
                Status = "Healthy",
                Message = "TechHive User Management API is running"
            });
        }
    }
}