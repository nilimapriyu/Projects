using BE.Models;
using BE.Services;
using Microsoft.AspNetCore.Mvc;

namespace BE.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AiController : ControllerBase
{
    private readonly IAiService _aiService;

    public AiController(IAiService aiService)
    {
        _aiService = aiService;
    }

    [HttpPost("smart-search")]
    public async Task<IActionResult> SmartSearch([FromBody] SmartSearchRequestDto request)
    {
        if (string.IsNullOrWhiteSpace(request.Query))
        {
            return BadRequest(new { message = "Search query is required." });
        }

        var result = await _aiService.SmartSearchAsync(request);
        return Ok(result);
    }

    [HttpPost("predict-eta")]
    public async Task<IActionResult> PredictEta([FromBody] EtaPredictionRequestDto request)
    {
        if (request.DistanceKm < 0)
        {
            return BadRequest(new { message = "Distance cannot be negative." });
        }

        var result = await _aiService.PredictEtaAsync(request);
        return Ok(result);
    }

    [HttpPost("analyze-reviews")]
    public async Task<IActionResult> AnalyzeReviews([FromBody] ReviewAnalysisRequestDto request)
    {
        if (request.Reviews == null || request.Reviews.Count == 0)
        {
            return BadRequest(new { message = "At least one review is required." });
        }

        var result = await _aiService.AnalyzeReviewsAsync(request);
        return Ok(result);
    }
}

