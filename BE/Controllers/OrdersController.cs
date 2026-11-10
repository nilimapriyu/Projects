using System.Security.Claims;
using BE.Common;
using BE.Models;
using BE.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BE.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class OrdersController : ControllerBase
{
    private readonly IOrderService _orderService;
    private readonly IRestaurantService _restaurantService;

    public OrdersController(IOrderService orderService, IRestaurantService restaurantService)
    {
        _orderService = orderService;
        _restaurantService = restaurantService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<OrderDto>>> GetMyOrders()
    {
        var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (!Guid.TryParse(userIdStr, out var userId))
        {
            return Unauthorized();
        }

        var role = User.FindFirst(ClaimTypes.Role)?.Value;

        if (role == "User")
        {
            var result = await _orderService.GetByCustomerIdAsync(userId);
            return Ok(result);
        }
        else if (role == "Hotel")
        {
            var restaurant = await _restaurantService.GetByOwnerIdAsync(userId);
            if (restaurant == null)
            {
                return Ok(Enumerable.Empty<OrderDto>());
            }
            var result = await _orderService.GetByRestaurantIdAsync(restaurant.Id);
            return Ok(result);
        }
        else if (role == "DeliveryPartner")
        {
            var result = await _orderService.GetByDeliveryPartnerIdAsync(userId);
            return Ok(result);
        }
        else if (role == "Admin")
        {
            var result = await _orderService.GetAllOrdersAsync();
            return Ok(result);
        }

        return Forbid();
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<OrderDto>> GetById(Guid id)
    {
        var result = await _orderService.GetByIdAsync(id);
        if (result == null)
        {
            return NotFound(new { message = "Order not found" });
        }

        var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (!Guid.TryParse(userIdStr, out var userId))
        {
            return Unauthorized();
        }

        var role = User.FindFirst(ClaimTypes.Role)?.Value;
        if (role == "User" && result.CustomerId != userId)
        {
            return Forbid();
        }
        if (role == "Hotel")
        {
            var restaurant = await _restaurantService.GetByOwnerIdAsync(userId);
            if (restaurant == null || result.RestaurantId != restaurant.Id)
            {
                return Forbid();
            }
        }
        if (role == "DeliveryPartner" && result.DeliveryPartnerId != userId)
        {
            return Forbid();
        }

        return Ok(result);
    }

    [HttpGet("{id}/invoice")]
    [Authorize(Roles = "Admin,User,Hotel")]
    public async Task<IActionResult> DownloadInvoice(Guid id)
    {
        var fileBytes = await _orderService.GenerateOrderInvoiceAsync(id);
        if (fileBytes == null)
        {
            return NotFound(new { message = "Order not found" });
        }

        var fileName = $"Invoice_ORD-{id.ToString()[..6].ToUpper()}.html";
        return File(fileBytes, "text/html", fileName);
    }


    // 📊 2. Bulk Export All Orders CSV
    [HttpGet("export-csv")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> ExportAllOrdersCsv()
    {
        var fileBytes = await _orderService.ExportOrdersToCsvAsync();
        var fileName = $"Zwigy_Global_Orders_{DateTime.UtcNow:yyyyMMdd}.csv";
        return File(fileBytes, "text/csv", fileName);
    }


    [HttpPost]
    [Authorize(Roles = "User")]
    public async Task<ActionResult<OrderDto>> Create([FromBody] OrderCreationDto creationDto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (!Guid.TryParse(userIdStr, out var customerId))
        {
            return Unauthorized();
        }

        var result = await _orderService.CreateAsync(customerId, creationDto);
        if (result == null)
        {
            return BadRequest(new { message = "Failed to create order. Verify menu items availability and restaurant details." });
        }

        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    [HttpGet("pending-delivery")]
    [Authorize(Roles = "DeliveryPartner")]
    public async Task<ActionResult<IEnumerable<OrderDto>>> GetPendingDeliveries()
    {
        var result = await _orderService.GetPendingDeliveriesAsync();
        return Ok(result);
    }

    [HttpPut("{id}/claim")]
    [Authorize(Roles = "DeliveryPartner")]
    public async Task<ActionResult<OrderDto>> ClaimOrder(Guid id)
    {
        var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (!Guid.TryParse(userIdStr, out var partnerId))
        {
            return Unauthorized();
        }

        var result = await _orderService.ClaimOrderAsync(id, partnerId);
        if (result == null)
        {
            return BadRequest(new { message = "Order could not be claimed. It may already be assigned or prepared." });
        }

        return Ok(result);
    }

    [HttpPut("{id}/status")]
    public async Task<ActionResult<OrderDto>> UpdateStatus(Guid id, [FromQuery] string status)
    {
        var order = await _orderService.GetByIdAsync(id);
        if (order == null)
        {
            return NotFound(new { message = "Order not found" });
        }

        var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (!Guid.TryParse(userIdStr, out var userId))
        {
            return Unauthorized();
        }

        var role = User.FindFirst(ClaimTypes.Role)?.Value;

        if (role == "Hotel")
        {
            var restaurant = await _restaurantService.GetByOwnerIdAsync(userId);
            if (restaurant == null || order.RestaurantId != restaurant.Id)
            {
                return Forbid();
            }

            if (status != "Preparing")
            {
                return BadRequest(new { message = "Hotels can only update status to Preparing." });
            }
        }
        else if (role == "DeliveryPartner")
        {
            if (order.DeliveryPartnerId != userId)
            {
                return Forbid();
            }

            if (status != "OutForDelivery" && status != "Delivered")
            {
                return BadRequest(new { message = "Delivery partners can only update status to OutForDelivery or Delivered." });
            }
        }
        else
        {
            return Forbid();
        }

        var result = await _orderService.UpdateStatusAsync(id, status);
        return Ok(result);
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "User")]
    public async Task<ActionResult<OrderDto>> UpdateOrder(
     Guid id,
     [FromBody] OrderUpdateDto updateDto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (!Guid.TryParse(userIdStr, out var userId))
        {
            return Unauthorized();
        }

        var existingOrder = await _orderService.GetByIdAsync(id);

        if (existingOrder == null)
        {
            return NotFound(new { message = "Order not found" });
        }

        // Customer can update only their own order
        if (existingOrder.CustomerId != userId)
        {
            return Forbid();
        }

        try
        {
            var result = await _orderService.UpdateOrderAsync(id, updateDto);

            if (result == null)
            {
                return NotFound(new { message = "Order not found" });
            }

            return Ok(result);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
    [HttpGet("paged")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<PagedResult<OrderDto>>> GetPagedOrders(
    [FromQuery] int pageNumber = 1,
    [FromQuery] int pageSize = 10)
    {
        var result = await _orderService.GetPagedOrdersAsync(pageNumber, pageSize);
        return Ok(result);
    }

    [HttpPut("{id}/cancel")]
    [Authorize(Roles = "User")]
    public async Task<ActionResult<OrderDto>> CancelOrder(Guid id)
    {
        var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (!Guid.TryParse(userIdStr, out var userId))
        {
            return Unauthorized();
        }

        var order = await _orderService.GetByIdAsync(id);
        if (order == null)
        {
            return NotFound(new { message = "Order not found" });
        }

        // Customer can cancel only their own order
        if (order.CustomerId != userId)
        {
            return Forbid();
        }

        var result = await _orderService.CancelOrderAsync(id);
        if (result == null)
        {
            return BadRequest(new { message = "Order cannot be cancelled. It may already be prepared or delivered." });
        }

        return Ok(result);
    }

    [HttpGet("filter")]
    [HttpGet("by-status")]
    [Authorize]
    public async Task<ActionResult<IEnumerable<OrderDto>>> GetOrdersByStatus([FromQuery] string status)
    {
        if (!Enum.TryParse<OrderStatus>(status, true, out var orderStatus))
        {
            return BadRequest(new { message = "Invalid status value." });
        }

        var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (!Guid.TryParse(userIdStr, out var userId))
        {
            return Unauthorized();
        }

        var role = User.FindFirst(ClaimTypes.Role)?.Value;

        if (role == "Admin")
        {
            var result = await _orderService.GetOrdersByStatusAsync(orderStatus);
            return Ok(result);
        }
        else if (role == "Hotel")
        {
            var restaurant = await _restaurantService.GetByOwnerIdAsync(userId);
            if (restaurant == null)
            {
                return Ok(Enumerable.Empty<OrderDto>());
            }

            var hotelOrders = await _orderService.GetByRestaurantIdAsync(restaurant.Id);
            var filtered = hotelOrders.Where(o => o.Status == orderStatus);
            return Ok(filtered);
        }
        else if (role == "User")
        {
            var userOrders = await _orderService.GetByCustomerIdAsync(userId);
            var filtered = userOrders.Where(o => o.Status == orderStatus);
            return Ok(filtered);
        }
        else if (role == "DeliveryPartner")
        {
            var partnerOrders = await _orderService.GetByDeliveryPartnerIdAsync(userId);
            var filtered = partnerOrders.Where(o => o.Status == orderStatus);
            return Ok(filtered);
        }

        return Forbid();
    }
}
