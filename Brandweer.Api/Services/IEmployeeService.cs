using Brandweer.Api.Dtos;

namespace Brandweer.Api.Services
{
    public interface IEmployeeService
    {
        Task<List<EmployeeDto>> GetAllAsync();
        Task<EmployeeDto?> GetByIdAsync(int id);
        Task<EmployeeDto> CreateAsync(EmployeeCreateUpdateDto dto);
        Task<EmployeeDto?> UpdateAsync(int id, EmployeeCreateUpdateDto dto);
        Task<bool> DeleteAsync(int id);
    }
}
