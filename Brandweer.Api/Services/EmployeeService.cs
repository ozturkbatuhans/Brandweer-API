using Brandweer.Api.Data;
using Brandweer.Api.Dtos;
using Brandweer.Api.Mappings;
using Brandweer.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Brandweer.Api.Services
{
    public class EmployeeService : IEmployeeService
    {
        private readonly AppDbContext _db;
        public EmployeeService(AppDbContext db) => _db = db;

        public async Task<List<EmployeeDto>> GetAllAsync()
        {
            return await _db.Employees
                .AsNoTracking()
                .Select(e => e.ToDto())
                .ToListAsync();
        }

        public async Task<EmployeeDto?> GetByIdAsync(int id)
        {
            var e = await _db.Employees.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
            return e?.ToDto();
        }

        public async Task<EmployeeDto> CreateAsync(EmployeeCreateUpdateDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.FirstName) || string.IsNullOrWhiteSpace(dto.LastName))
                throw new ArgumentException("FirstName and LastName are required.");

            var e = new Employee();
            e.UpdateFromDto(dto);

            _db.Employees.Add(e);
            await _db.SaveChangesAsync();
            return e.ToDto();
        }

        public async Task<EmployeeDto?> UpdateAsync(int id, EmployeeCreateUpdateDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.FirstName) || string.IsNullOrWhiteSpace(dto.LastName))
                throw new ArgumentException("FirstName and LastName are required.");

            var e = await _db.Employees.FindAsync(id);
            if (e == null) return null;

            e.UpdateFromDto(dto);
            await _db.SaveChangesAsync();
            return e.ToDto();
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var e = await _db.Employees.FindAsync(id);
            if (e == null) return false;

            _db.Employees.Remove(e);
            await _db.SaveChangesAsync();
            return true;
        }
    }
}
