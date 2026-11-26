using Microsoft.AspNetCore.Mvc;
using WebApplication1.DTOs;
using WebApplication1.Services;

namespace WebApplication1.Controllers
{
    [ApiController]
    [Route("api/carts")]
    public class CartsController : ControllerBase
    {
        private readonly ICartService _service;

        public CartsController(ICartService service)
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
            var cart = await _service.GetByIdAsync(id, ct);
            if (cart is null) return NotFound();
            return Ok(cart);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateCartDTO dto, CancellationToken ct)
        {
            var cart = await _service.CreateAsync(dto, ct);
            return CreatedAtAction(nameof(GetById), new { id = cart.ID_carts }, cart);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, UpdateCartDTO dto, CancellationToken ct)
        {
            var cart = await _service.UpdateAsync(id, dto, ct);
            if (cart is null) return NotFound();
            return Ok(cart);
        }

        [HttpPatch("{id}")]
        public async Task<IActionResult> Patch(int id, PatchCartDTO dto, CancellationToken ct)
        {
            var cart = await _service.PatchAsync(id, dto, ct);
            if (cart is null) return NotFound();
            return Ok(cart);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id, CancellationToken ct)
        {
            var deleted = await _service.DeleteAsync(id, ct);
            if (!deleted) return NotFound();
            return NoContent();
        }
    }
}