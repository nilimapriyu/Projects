using Microsoft.AspNetCore.Mvc;
using TradingBot.Core.Entities;
using TradingBot.Core.Interfaces.Repositories;

namespace TradingBot.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class WatchlistController : ControllerBase
{
    private readonly IUnitOfWork _uow;

    public WatchlistController(IUnitOfWork uow)
    {
        _uow = uow;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<WatchlistItem>>> GetWatchlist()
    {
        var list = await _uow.Watchlist.GetActiveWatchlistAsync();
        return Ok(list);
    }

    [HttpPost]
    public async Task<ActionResult<WatchlistItem>> AddStock([FromBody] WatchlistItem item)
    {
        var existing = await _uow.Watchlist.GetBySymbolAsync(item.Symbol);
        if (existing != null)
        {
            return BadRequest(new { message = $"Symbol {item.Symbol} already exists in watchlist." });
        }

        item.AddedAt = DateTime.UtcNow;
        item.IsActive = true;
        await _uow.Watchlist.AddAsync(item);
        await _uow.SaveChangesAsync();

        return CreatedAtAction(nameof(GetWatchlist), new { id = item.Id }, item);
    }
}
