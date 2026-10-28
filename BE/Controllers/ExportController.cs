using BE.Services.Export;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BE.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin")]
public class ExportController : ControllerBase
{
    private readonly IDictionary<string, IExportStrategy> _strategies;

    public ExportController(IEnumerable<IExportStrategy> strategies)
    {
        _strategies = strategies.ToDictionary(s => s.EntityType.ToLowerInvariant(), s => s);
    }

    [HttpGet("{entityType}")]
    public async Task<IActionResult> ExportToCsv(string entityType)
    {
        var key = entityType.Trim().ToLowerInvariant();
        if (!_strategies.TryGetValue(key, out var strategy))
        {
            return BadRequest(new { message = $"Invalid entity type '{entityType}'. Supported: {string.Join(", ", _strategies.Keys)}" });
        }
        var (fileBytes, fileName) = await strategy.GenerateCsvAsync();
        return File(fileBytes, "text/csv", fileName);
    }
}
