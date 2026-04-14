using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OsGestor.API.Middleware;
using OsGestor.Application.DTOs;
using OsGestor.Application.Services;

namespace OsGestor.API.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class CustomersController(CustomerService customerService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> List([FromQuery] string? search) =>
        Ok(await customerService.ListAsync(User.GetTenantId(), search));

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> Get(Guid id)
    {
        var customer = await customerService.GetAsync(User.GetTenantId(), id);
        return customer is null ? NotFound() : Ok(customer);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CustomerRequest req)
    {
        var customer = await customerService.CreateAsync(User.GetTenantId(), req);
        return CreatedAtAction(nameof(Get), new { id = customer.Id }, customer);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] CustomerRequest req)
    {
        var ok = await customerService.UpdateAsync(User.GetTenantId(), id, req);
        return ok ? NoContent() : NotFound();
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var ok = await customerService.DeleteAsync(User.GetTenantId(), id);
        return ok ? NoContent() : NotFound();
    }
}
