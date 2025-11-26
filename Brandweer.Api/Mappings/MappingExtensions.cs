using System.Linq;
using Brandweer.Api.Dtos;
using Brandweer.Api.Models;

namespace Brandweer.Api.Mappings
{
    public static class MappingExtensions
    {
        public static VehicleDto ToDto(this Vehicle v) => new VehicleDto
        {
            Id = v.Id,
            Name = v.Name,
            Description = v.Description,
            Capacity = v.Capacity
        };

        public static VehicleSummaryDto ToSummaryDto(this Vehicle v)
        {
            var assigned = v.VehicleEmployees?.Count ?? 0;
            return new VehicleSummaryDto
            {
                Id = v.Id,
                Name = v.Name,
                Capacity = v.Capacity,
                AssignedCount = assigned
            };
        }

        public static EmployeeDto ToDto(this Employee e) => new EmployeeDto
        {
            Id = e.Id,
            FirstName = e.FirstName,
            LastName = e.LastName
        };

        public static void UpdateFromDto(this Vehicle v, VehicleCreateUpdateDto dto)
        {
            v.Name = dto.Name;
            v.Description = dto.Description;
            v.Capacity = dto.Capacity;
        }

        public static void UpdateFromDto(this Employee e, EmployeeCreateUpdateDto dto)
        {
            e.FirstName = dto.FirstName;
            e.LastName = dto.LastName;
        }
    }
}
