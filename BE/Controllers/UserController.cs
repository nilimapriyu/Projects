using Microsoft.AspNetCore.Mvc;

namespace BE.Controllers;

[ApiController]
[Route("api/user")]
public class UserController : ControllerBase
{
    [HttpGet("profile")]
    public IActionResult GetProfile()
    {
        // For demonstration purposes, returning a hardcoded user profile
        return Ok(new { name = "Zenith Team", role = "Admin" });
    }
}
