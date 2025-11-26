using Brandweer.Api.Data;
using Brandweer.Api.Dtos;
using Brandweer.Api.Mappings;
using Brandweer.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Brandweer.Api.Services
{
    public class VehicleService : IVehicleService
    {
        private readonly AppDbContext _db;
        public VehicleService(AppDbContext db) => _db = db;

        public async Task<List<VehicleDto>> GetAllAsync()
            => await _db.Vehicles.AsNoTracking().Select(v => v.ToDto()).ToListAsync();

        public async Task<VehicleDto?> GetByIdAsync(int id)
        {
            var v = await _db.Vehicles.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
            return v?.ToDto();
        }

        public async Task<List<VehicleSummaryDto>> GetSummaryListAsync()
            => await _db.Vehicles.Include(v => v.VehicleEmployees)
                .AsNoTracking()
                .Select(v => v.ToSummaryDto())
                .ToListAsync();

        public async Task<VehicleSummaryDto?> GetSummaryByIdAsync(int id)
        {
            var v = await _db.Vehicles.Include(x => x.VehicleEmployees)
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id);
            return v?.ToSummaryDto();
        }

        public async Task<VehicleDto> CreateAsync(VehicleCreateUpdateDto dto)
        {
            if (dto.Capacity < 0) throw new ArgumentException("Capacity cannot be negative.");
            var v = new Vehicle();
            v.UpdateFromDto(dto);
            _db.Vehicles.Add(v);
            await _db.SaveChangesAsync();
            return v.ToDto();
        }

        public async Task<VehicleDto?> UpdateAsync(int id, VehicleCreateUpdateDto dto)
        {
            if (dto.Capacity < 0) throw new ArgumentException("Capacity cannot be negative.");
            var v = await _db.Vehicles.FindAsync(id);
            if (v == null) return null;

            v.UpdateFromDto(dto);
            await _db.SaveChangesAsync();
            return v.ToDto();
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var v = await _db.Vehicles.FindAsync(id);
            if (v == null) return false;
            _db.Vehicles.Remove(v);
            await _db.SaveChangesAsync();
            return true;
        }

        public async Task<bool> AssignAsync(int vehicleId, int employeeId)
        {
            var v = await _db.Vehicles.Include(x => x.VehicleEmployees).FirstOrDefaultAsync(x => x.Id == vehicleId);
            var e = await _db.Employees.FindAsync(employeeId);
            if (v == null || e == null) return false;

            if (v.VehicleEmployees.Count >= v.Capacity)
                throw new InvalidOperationException("Vehicle capacity is full.");

            if (await _db.VehicleEmployees.AnyAsync(ve => ve.VehicleId == vehicleId && ve.EmployeeId == employeeId))
                return true;

            _db.VehicleEmployees.Add(new VehicleEmployee { VehicleId = vehicleId, EmployeeId = employeeId });
            await _db.SaveChangesAsync();
            return true;
        }

        public async Task<bool> RemoveEmployeeAsync(int vehicleId, int employeeId)
        {
            var vehicle = await _db.Vehicles.Include(v => v.VehicleEmployees)
                .FirstOrDefaultAsync(v => v.Id == vehicleId);
            if (vehicle == null) return false;

            var assignment = vehicle.VehicleEmployees
                .FirstOrDefault(ve => ve.EmployeeId == employeeId);
            if (assignment == null) return false;

            _db.VehicleEmployees.Remove(assignment);
            await _db.SaveChangesAsync();
            return true;
        }
    }
}
