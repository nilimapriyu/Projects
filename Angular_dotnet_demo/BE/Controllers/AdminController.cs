using BE.Models;
using BE.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BE.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin")] // केवल Admin रोल वाले यूज़र्स ही इसे एक्सेस कर पाएँगे
public class AdminController : ControllerBase
{
    private readonly IAdminService _adminService;

    // Service को Inject कर रहे हैं
    public AdminController(IAdminService adminService)
    {
        _adminService = adminService;
    }

    // GET: api/Admin/dashboard-stats
    [HttpGet("dashboard-stats")]
    public async Task<ActionResult<AdminDashboardStatsDto>> GetDashboardStats()
    {
        var stats = await _adminService.GetDashboardStatsAsync();
        return Ok(stats);
    }
}
