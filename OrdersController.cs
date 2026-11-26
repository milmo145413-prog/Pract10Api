using Microsoft.AspNetCore.Mvc;
using WebApplication1.DTOs;
using WebApplication1.Services;

namespace WebApplication1.Controllers
{
    [ApiController]
    [Route("api/orders")]
    public class OrdersController : ControllerBase
    {
        private readonly IOrderService _service;

        public OrdersController(IOrderService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll(int page = 1, int pageSize = 10, CancellationToken ct = default)
        {
            if (page < 1) page = 1;
            if (pageSize < 1) pageSize = 10;

            var (items, total) = await _service.GetAllAsync(page, pageSize, ct);
            Response.Headers["X-Total-Count"] = total.ToString();
            return Ok(items);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id, CancellationToken ct)
        {
            var order = await _service.GetByIdAsync(id, ct);
            if (order is null) return NotFound();
            return Ok(order);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateOrderDTO dto, CancellationToken ct)
        {
            var order = await _service.CreateAsync(dto, ct);
            return CreatedAtAction(nameof(GetById), new { id = order.ID_orders }, order);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, UpdateOrderDTO dto, CancellationToken ct)
        {
            var order = await _service.UpdateAsync(id, dto, ct);
            if (order is null) return NotFound();
            return Ok(order);
        }

        [HttpPatch("{id}")]
        public async Task<IActionResult> Patch(int id, PatchOrderDTO dto, CancellationToken ct)
        {
            var order = await _service.PatchAsync(id, dto, ct);
            if (order is null) return NotFound();
            return Ok(order);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id, CancellationToken ct)
        {
            var deleted = await _service.DeleteAsync(id, ct);
            if (!deleted) return NotFound();
            return NoContent();
        }

        [HttpPost("{id}/place")]
        public async Task<IActionResult> PlaceOrder(int id, CancellationToken ct)
        {
            try
            {
                var order = await _service.PlaceOrderAsync(id, ct);
                return Ok(order);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { error = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpPost("{id}/cancel")]
        public async Task<IActionResult> CancelOrder(int id, CancellationToken ct)
        {
            try
            {
                var order = await _service.CancelOrderAsync(id, ct);
                return Ok(order);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { error = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }
    }
}