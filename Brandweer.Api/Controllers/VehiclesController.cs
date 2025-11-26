using Brandweer.Api.Dtos;
using Brandweer.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace Brandweer.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class VehiclesController : ControllerBase
    {
        private readonly IVehicleService _service;
        public VehiclesController(IVehicleService service) => _service = service;

        [HttpGet("summary")]
        public async Task<ActionResult<List<VehicleSummaryDto>>> GetSummary()
            => await _service.GetSummaryListAsync();

        [HttpGet("{id:int}/summary")]
        public async Task<ActionResult<VehicleSummaryDto?>> GetSummaryById(int id)
        {
            var result = await _service.GetSummaryByIdAsync(id);
            return result is null ? NotFound() : Ok(result);
        }

        [HttpGet]
        public async Task<ActionResult<List<VehicleDto>>> Get()
            => await _service.GetAllAsync();

        [HttpGet("{id:int}")]
        public async Task<ActionResult<VehicleDto>> GetById(int id)
        {
            var v = await _service.GetByIdAsync(id);
            return v is null ? NotFound() : Ok(v);
        }

        [HttpPost]
        public async Task<ActionResult<VehicleDto>> Create(VehicleCreateUpdateDto dto)
        {
            var created = await _service.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpPut("{id:int}")]
        public async Task<ActionResult<VehicleDto>> Update(int id, VehicleCreateUpdateDto dto)
        {
            var updated = await _service.UpdateAsync(id, dto);
            return updated is null ? NotFound() : Ok(updated);
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var ok = await _service.DeleteAsync(id);
            return ok ? NoContent() : NotFound();
        }

        // Assign person to vehicle
        [HttpPost("{vehicleId:int}/assign/{employeeId:int}")]
        public async Task<IActionResult> Assign(int vehicleId, int employeeId)
        {
            var ok = await _service.AssignAsync(vehicleId, employeeId);
            return ok ? NoContent() : NotFound();
        }

        // Remove person from vehicle
        [HttpDelete("{vehicleId:int}/remove/{employeeId:int}")]
        public async Task<IActionResult> RemoveEmployee(int vehicleId, int employeeId)
        {
            var success = await _service.RemoveEmployeeAsync(vehicleId, employeeId);
            if (!success) return NotFound();
            return NoContent();
        }
    }
}
