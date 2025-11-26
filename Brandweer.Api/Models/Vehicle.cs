using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Brandweer.Api.Models
{
    public class Vehicle
    {
        public int Id { get; set; }

        [Required, StringLength(100)]
        public string Name { get; set; } = null!;

        [StringLength(500)]
        public string? Description { get; set; }

        [Range(0, 1000)]
        public int Capacity { get; set; }

        public ICollection<VehicleEmployee> VehicleEmployees { get; set; } = new List<VehicleEmployee>();
    }
}
