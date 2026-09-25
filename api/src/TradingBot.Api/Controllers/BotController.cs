using Microsoft.AspNetCore.Mvc;
using TradingBot.Core.DTOs;
using TradingBot.Core.Entities;
using TradingBot.Core.Interfaces.Repositories;
using TradingBot.Core.Interfaces.Services;

namespace TradingBot.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BotController : ControllerBase
{
    private readonly ITradingEngineService _engine;
    private readonly IUnitOfWork _uow;

    public BotController(ITradingEngineService engine, IUnitOfWork uow)
    {
        _engine = engine;
        _uow = uow;
    }

    [HttpGet("status")]
    public async Task<ActionResult<BotStatusDto>> GetStatus()
    {
        var status = await _engine.GetBotStatusAsync();
        return Ok(status);
    }

    [HttpGet("config")]
    public async Task<ActionResult<BotConfiguration>> GetConfig()
    {
        var config = await _uow.BotConfig.GetActiveConfigAsync();
        return Ok(config);
    }

    [HttpPost("config")]
    public async Task<IActionResult> UpdateConfig([FromBody] UpdateConfigDto dto)
    {
        await _engine.UpdateConfigurationAsync(dto);
        return Ok(new { message = "Configuration updated successfully." });
    }

    [HttpPost("square-off-all")]
    public async Task<IActionResult> SquareOffAll([FromQuery] string reason = "User manual trigger")
    {
        await _engine.SquareOffAllPositionsAsync(reason);
        return Ok(new { message = "All positions squared off successfully." });
    }
}
