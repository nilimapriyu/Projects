using System.Security.Claims;
using BE.Models;
using BE.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BE.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RestaurantsController : ControllerBase
{
    private readonly IRestaurantService _restaurantService;

    public RestaurantsController(IRestaurantService restaurantService)
    {
        _restaurantService = restaurantService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<RestaurantDto>>> GetAll([FromQuery] bool includePending = false)
    {
        if (includePending)
        {
            var role = User.FindFirst(ClaimTypes.Role)?.Value;
            if (role != "Admin")
            {
                return Forbid();
            }
        }

        var result = await _restaurantService.GetAllAsync(includePending);
        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<RestaurantDto>> GetById(Guid id)
    {
        var result = await _restaurantService.GetByIdAsync(id);
        if (result == null)
        {
            return NotFound(new { message = "Restaurant not found" });
        }
        return Ok(result);
    }

    [HttpGet("my-restaurant")]
    [Authorize(Roles = "Hotel")]
    public async Task<ActionResult<RestaurantDto>> GetMyRestaurant()
    {
        var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (!Guid.TryParse(userIdStr, out var ownerId))
        {
            return Unauthorized();
        }

        var result = await _restaurantService.GetByOwnerIdAsync(ownerId);
        if (result == null)
        {
            return NotFound(new { message = "You have not registered a restaurant yet." });
        }
        return Ok(result);
    }

    [HttpPost]
    [Authorize(Roles = "Hotel")]
    public async Task<ActionResult<RestaurantDto>> Create([FromBody] CreateRestaurantDto createDto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (!Guid.TryParse(userIdStr, out var ownerId))
        {
            return Unauthorized();
        }

        var existing = await _restaurantService.GetByOwnerIdAsync(ownerId);
        if (existing != null)
        {
            return BadRequest(new { message = "Hotel owners can only register one restaurant" });
        }

        var result = await _restaurantService.CreateAsync(ownerId, createDto);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    [HttpPut("{id}/approve")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<RestaurantDto>> Approve(Guid id, [FromQuery] bool isApproved = true)
    {
        var result = await _restaurantService.ApproveRestaurantAsync(id, isApproved);
        if (result == null)
        {
            return NotFound(new { message = "Restaurant not found to approve." });
        }
        return Ok(result);
    }
}
