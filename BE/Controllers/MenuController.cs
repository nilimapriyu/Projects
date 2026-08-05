using System.Security.Claims;
using BE.Models;
using BE.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BE.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MenuController : ControllerBase
{
    private readonly IMenuService _menuService;
    private readonly IRestaurantService _restaurantService;

    public MenuController(IMenuService menuService, IRestaurantService restaurantService)
    {
        _menuService = menuService;
        _restaurantService = restaurantService;
    }

    [HttpGet("restaurant/{restaurantId}")]
    public async Task<ActionResult<IEnumerable<MenuItemDto>>> GetByRestaurant(Guid restaurantId, [FromQuery] bool onlyAvailable = false)
    {
        var result = await _menuService.GetByRestaurantIdAsync(restaurantId, onlyAvailable);
        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<MenuItemDto>> GetById(Guid id)
    {
        var result = await _menuService.GetByIdAsync(id);
        if (result == null)
        {
            return NotFound(new { message = "Menu item not found" });
        }
        return Ok(result);
    }

    [HttpPost]
    [Authorize(Roles = "Hotel")]
    public async Task<ActionResult<MenuItemDto>> Create([FromBody] CreateMenuItemDto createDto)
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

        var restaurant = await _restaurantService.GetByIdAsync(createDto.RestaurantId);
        if (restaurant == null || restaurant.OwnerId != ownerId)
        {
            return Forbid();
        }

        var result = await _menuService.CreateAsync(createDto);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Hotel")]
    public async Task<ActionResult<MenuItemDto>> Update(Guid id, [FromBody] UpdateMenuItemDto updateDto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var menuItem = await _menuService.GetByIdAsync(id);
        if (menuItem == null)
        {
            return NotFound(new { message = "Menu item not found" });
        }

        var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (!Guid.TryParse(userIdStr, out var ownerId))
        {
            return Unauthorized();
        }

        var restaurant = await _restaurantService.GetByIdAsync(menuItem.RestaurantId);
        if (restaurant == null || restaurant.OwnerId != ownerId)
        {
            return Forbid();
        }

        var result = await _menuService.UpdateAsync(id, updateDto);
        return Ok(result);
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Hotel")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var menuItem = await _menuService.GetByIdAsync(id);
        if (menuItem == null)
        {
            return NotFound(new { message = "Menu item not found" });
        }

        var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (!Guid.TryParse(userIdStr, out var ownerId))
        {
            return Unauthorized();
        }

        var restaurant = await _restaurantService.GetByIdAsync(menuItem.RestaurantId);
        if (restaurant == null || restaurant.OwnerId != ownerId)
        {
            return Forbid();
        }

        await _menuService.DeleteAsync(id);
        return Ok(new { message = "Menu item deleted successfully" });
    }
}
