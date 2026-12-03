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
    public async Task<ActionResult<MarketQuoteDto>> GetQuote([FromQuery] string symbol, [FromQuery] string exchange = "NSE")
    {
        if (string.IsNullOrWhiteSpace(symbol))
        {
            return BadRequest(new { message = "Symbol is required." });
        }

        var quote = await _marketData.GetRealQuoteAsync(symbol, "", exchange);
        return Ok(quote);
    }

    [HttpGet("candles")]
    public async Task<ActionResult<List<Candle>>> GetCandles(
        [FromQuery] string symbol, 
        [FromQuery] string interval = "5m", 
        [FromQuery] int count = 2000,
        [FromQuery] DateTime? startDate = null,
        [FromQuery] DateTime? endDate = null,
        [FromQuery] long? beforeTimestamp = null,
        [FromQuery] string exchange = "NSE")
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

        if (beforeTimestamp.HasValue && beforeTimestamp.Value > 0)
        {
            var older = await _marketData.GetOlderCandlesAsync(symbol, "", candleInterval, beforeTimestamp.Value, count, exchange);
            return Ok(older);
        }

        if (startDate.HasValue && endDate.HasValue)
        {
            var rangeCandles = await _marketData.GetHistoricalCandlesDateRangeAsync(symbol, "", candleInterval, startDate.Value, endDate.Value, exchange);
            return Ok(rangeCandles);
        }

        var candles = await _marketData.GetRealHistoricalCandlesAsync(symbol, "", candleInterval, count, exchange);
        return Ok(candles);
    }

    [HttpGet("candles/older")]
    public async Task<ActionResult<List<Candle>>> GetOlderCandles(
        [FromQuery] string symbol,
        [FromQuery] string interval = "5m",
        [FromQuery] long beforeTimestamp = 0,
        [FromQuery] int count = 500,
        [FromQuery] string exchange = "NSE")
    {
        if (string.IsNullOrWhiteSpace(symbol) || beforeTimestamp <= 0)
        {
            return BadRequest(new { message = "Symbol and valid beforeTimestamp are required." });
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

        var older = await _marketData.GetOlderCandlesAsync(symbol, "", candleInterval, beforeTimestamp, count, exchange);
        return Ok(older);
    }

    [HttpGet("search")]
    public async Task<ActionResult<List<MarketSearchDto>>> Search([FromQuery] string query = "", [FromQuery] string exchange = "ALL")
    {
        var results = await _marketData.SearchInstrumentsAsync(query, exchange);
        return Ok(results);
    }

    [HttpGet("option-chain")]
    public async Task<ActionResult<OptionChainDto>> GetOptionChain(
        [FromQuery] string underlying = "NIFTY", 
        [FromQuery] string? expiry = null)
    {
        var chain = await _marketData.GetOptionChainAsync(underlying, expiry);
        return Ok(chain);
    }

    [HttpPost("backtest")]
    public async Task<ActionResult<BacktestResultDto>> RunBacktest([FromBody] BacktestRequestDto request)
    {
        if (request == null || string.IsNullOrWhiteSpace(request.Symbol))
        {
            return BadRequest(new { message = "Symbol is required for backtest." });
        }

        var result = await _marketData.RunHistoricalBacktestAsync(request);
        return Ok(result);
    }

    [HttpGet("fno/suggestion")]
    public async Task<ActionResult<FnoSignalDto>> GetFnoSuggestion(
        [FromQuery] string underlying = "NIFTY",
        [FromQuery] decimal capitalLimit = 100000m)
    {
        var suggestion = await _marketData.GetFnoAiTradeSuggestionAsync(underlying, capitalLimit);
        return Ok(suggestion);
    }

    [HttpPost("fno/backtest")]
    public async Task<ActionResult<BacktestResultDto>> RunFnoBacktest([FromBody] FnoBacktestRequestDto request)
    {
        if (request == null || string.IsNullOrWhiteSpace(request.Underlying))
        {
            return BadRequest(new { message = "Underlying is required for F&O backtest." });
        }

        var result = await _marketData.RunFnoHistoricalBacktestAsync(request);
        return Ok(result);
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

    [HttpGet("ai/outlook")]
    public async Task<ActionResult<AiMarketOutlookDto>> GetAiOutlook()
    {
        var outlook = await _marketData.GetAiMarketOutlookAsync();
        return Ok(outlook);
    }

    [HttpGet("ai/alert")]
    public async Task<ActionResult<AiContextTradeAlertDto>> GetAiTradeAlert(
        [FromQuery] string symbol = "NIFTY",
        [FromQuery] bool isFno = false,
        [FromQuery] string exchange = "NSE",
        [FromQuery] decimal capitalLimit = 100000m)
    {
        var alert = await _marketData.GetAiContextTradeAlertAsync(symbol, isFno, exchange, capitalLimit);
        return Ok(alert);
    }

    [HttpPost("ai/chat")]
    public async Task<ActionResult<AiChatResponseDto>> PostAiChat([FromBody] AiChatRequestDto request)
    {
        if (request == null)
        {
            return BadRequest(new { message = "Chat request body is required." });
        }

        var response = await _marketData.ProcessAiChatAsync(request);
        return Ok(response);
    }
}
