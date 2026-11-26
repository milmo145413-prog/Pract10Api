using Microsoft.AspNetCore.Mvc;
using WebApplication1.DTOs;
using WebApplication1.Services;

namespace WebApplication1.Controllers
{
    [ApiController]
    [Route("api/roles")]
    public class RolesController : ControllerBase
    {
        private readonly IRoleService _service;

        public RolesController(IRoleService service)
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
            var role = await _service.GetByIdAsync(id, ct);
            if (role is null) return NotFound();
            return Ok(role);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateRoleDTO dto, CancellationToken ct)
        {
            var role = await _service.CreateAsync(dto, ct);
            return CreatedAtAction(nameof(GetById), new { id = role.ID_roles }, role);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, UpdateRoleDTO dto, CancellationToken ct)
        {
            var role = await _service.UpdateAsync(id, dto, ct);
            if (role is null) return NotFound();
            return Ok(role);
        }

        [HttpPatch("{id}")]
        public async Task<IActionResult> Patch(int id, PatchRoleDTO dto, CancellationToken ct)
        {
            var role = await _service.PatchAsync(id, dto, ct);
            if (role is null) return NotFound();
            return Ok(role);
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