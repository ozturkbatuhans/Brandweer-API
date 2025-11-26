using Brandweer.Api.Dtos;

namespace Brandweer.Api.Services
{
    public interface IVehicleService
    {
        Task<List<VehicleDto>> GetAllAsync();
        Task<VehicleDto?> GetByIdAsync(int id);
        Task<List<VehicleSummaryDto>> GetSummaryListAsync();
        Task<VehicleSummaryDto?> GetSummaryByIdAsync(int id);
        Task<VehicleDto> CreateAsync(VehicleCreateUpdateDto dto);
        Task<VehicleDto?> UpdateAsync(int id, VehicleCreateUpdateDto dto);
        Task<bool> DeleteAsync(int id);
        Task<bool> AssignAsync(int vehicleId, int employeeId);
        Task<bool> RemoveEmployeeAsync(int vehicleId, int employeeId);
    }
}
