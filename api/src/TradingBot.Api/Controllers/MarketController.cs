using Microsoft.AspNetCore.Mvc;
using TradingBot.Core.DTOs;
using TradingBot.Core.Entities;
using TradingBot.Core.Enums;
using TradingBot.Core.Interfaces.Services;

namespace TradingBot.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MarketController : ControllerBase
{
    private readonly IMarketDataService _marketData;

    public MarketController(IMarketDataService marketData)
    {
        _marketData = marketData;
    }

    [HttpGet("quote")]
    public async Task<ActionResult<MarketQuoteDto>> GetQuote([FromQuery] string symbol)
    {
        if (string.IsNullOrWhiteSpace(symbol))
        {
            return BadRequest(new { message = "Symbol is required." });
        }

        var quote = await _marketData.GetRealQuoteAsync(symbol, "");
        return Ok(quote);
    }

    [HttpGet("candles")]
    public async Task<ActionResult<List<Candle>>> GetCandles([FromQuery] string symbol, [FromQuery] string interval = "5m", [FromQuery] int count = 100)
    {
        if (string.IsNullOrWhiteSpace(symbol))
        {
            return BadRequest(new { message = "Symbol is required." });
        }

        var candleInterval = interval.ToLower() switch
        {
            "1m" => CandleInterval.OneMinute,
            "5m" => CandleInterval.FiveMinutes,
            "15m" => CandleInterval.FifteenMinutes,
            "1h" => CandleInterval.OneHour,
            "1d" => CandleInterval.OneDay,
            _ => CandleInterval.FiveMinutes
        };

        var candles = await _marketData.GetRealHistoricalCandlesAsync(symbol, "", candleInterval, count);
        return Ok(candles);
    }

    [HttpGet("status")]
    public ActionResult GetStatus()
    {
        return Ok(new
        {
            isMarketOpen = _marketData.IsMarketOpen(),
            marketStatusText = _marketData.GetMarketStatusText()
        });
    }
}
