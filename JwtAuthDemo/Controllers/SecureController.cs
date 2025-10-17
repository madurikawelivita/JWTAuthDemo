using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace JwtAuthDemo.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SecureController : ControllerBase
    {
        [HttpGet("data")]
        [Authorize]
        public IActionResult GetSecureDate()
        {
            var username = User.Identity?.Name ?? "Unknown";
            return Ok(new { message = $"Hello {username}, you accessed a protected route!" });
        }
    }
}