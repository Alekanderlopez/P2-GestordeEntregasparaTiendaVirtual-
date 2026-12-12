using Gestordeentrega.Application.Contract;
using Gestordeentrega.Application.Dtos.Order;
using Microsoft.AspNetCore.Mvc;

namespace Gestordeentrega.api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrdersController(IOrderService service) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Get([FromQuery] string? status) =>
        Ok(string.IsNullOrWhiteSpace(status)
            ? await service.GetAllAsync()
            : await service.GetAllAsync(status));

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id) =>
        await service.GetByIdAsync(id) is { } dto ? Ok(dto) : NotFound();

    [HttpPost]
    public async Task<IActionResult> Create(OrderCreateDto dto)
    {
        var created = await service.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, OrderUpdateDto dto) =>
        await service.UpdateAsync(id, dto) ? NoContent() : NotFound();

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id) =>
        await service.DeleteAsync(id) ? NoContent() : NotFound();
}
