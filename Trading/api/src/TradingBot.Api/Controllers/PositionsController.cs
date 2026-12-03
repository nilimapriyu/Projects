using Microsoft.AspNetCore.Mvc;
using TradingBot.Core.Entities;
using TradingBot.Core.Interfaces.Repositories;
using TradingBot.Core.Interfaces.Services;

namespace TradingBot.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PositionsController : ControllerBase
{
    private readonly IUnitOfWork _uow;
    private readonly ITradingEngineService _engine;

    public PositionsController(IUnitOfWork uow, ITradingEngineService engine)
    {
        _uow = uow;
        _engine = engine;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<Position>>> GetOpenPositions()
    {
        var positions = await _uow.Positions.GetOpenPositionsAsync();
        return Ok(positions);
    }

    [HttpPost("{id:long}/close")]
    public async Task<IActionResult> ClosePosition(long id)
    {
        await _engine.ClosePositionAsync(id);
        return Ok(new { message = $"Position {id} closed successfully." });
    }
}
