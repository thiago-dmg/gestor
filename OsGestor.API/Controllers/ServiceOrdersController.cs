using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OsGestor.API.Middleware;
using OsGestor.Application.DTOs;
using OsGestor.Application.Services;

namespace OsGestor.API.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class ServiceOrdersController(ServiceOrderService orderService) : ControllerBase
{
    [HttpGet("dashboard")]
    public async Task<IActionResult> Dashboard() =>
        Ok(await orderService.DashboardAsync(User.GetTenantId()));

    [HttpGet]
    public async Task<IActionResult> List([FromQuery] string? status, [FromQuery] string? search) =>
        Ok(await orderService.ListAsync(User.GetTenantId(), status, search));

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> Get(Guid id)
    {
        var order = await orderService.GetAsync(User.GetTenantId(), id);
        return order is null ? NotFound() : Ok(order);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] ServiceOrderRequest req)
    {
        var order = await orderService.CreateAsync(User.GetTenantId(), req);
        return CreatedAtAction(nameof(Get), new { id = order.Id }, order);
    }

    [HttpPatch("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] ServiceOrderUpdateRequest req)
    {
        var ok = await orderService.UpdateAsync(User.GetTenantId(), id, req);
        return ok ? NoContent() : NotFound();
    }
}
