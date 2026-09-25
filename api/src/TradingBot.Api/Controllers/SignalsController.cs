using Microsoft.AspNetCore.Mvc;
using TradingBot.Core.Entities;
using TradingBot.Core.Interfaces.Repositories;

namespace TradingBot.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SignalsController : ControllerBase
{
    private readonly IUnitOfWork _uow;

    public SignalsController(IUnitOfWork uow)
    {
        _uow = uow;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<TradingSignal>>> GetSignals([FromQuery] int limit = 50)
    {
        var signals = await _uow.Signals.GetRecentSignalsAsync(limit);
        return Ok(signals);
    }
}
