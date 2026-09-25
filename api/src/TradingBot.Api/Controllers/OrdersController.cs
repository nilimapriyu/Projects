using Microsoft.AspNetCore.Mvc;
using TradingBot.Core.DTOs;
using TradingBot.Core.Entities;
using TradingBot.Core.Interfaces.Repositories;
using TradingBot.Core.Interfaces.Services;

namespace TradingBot.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly IUnitOfWork _uow;
    private readonly ITradingEngineService _engine;

    public OrdersController(IUnitOfWork uow, ITradingEngineService engine)
    {
        _uow = uow;
        _engine = engine;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<Order>>> GetOrders([FromQuery] int limit = 50)
    {
        var orders = await _uow.Orders.GetRecentOrdersAsync(limit);
        return Ok(orders);
    }

    [HttpPost]
    public async Task<ActionResult<Order>> PlaceOrder([FromBody] PlaceOrderDto dto)
    {
        var order = await _engine.ExecuteManualOrderAsync(dto);
        return Ok(order);
    }
}
