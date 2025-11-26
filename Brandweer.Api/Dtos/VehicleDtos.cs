using System.ComponentModel.DataAnnotations;

namespace Brandweer.Api.Dtos
{
    public class VehicleDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string? Description { get; set; }
        public int Capacity { get; set; }
    }

    public class VehicleCreateUpdateDto
    {
        [Required, StringLength(100)]
        public string Name { get; set; } = null!;

        [StringLength(500)]
        public string? Description { get; set; }

        [Range(0, 1000, ErrorMessage = "Sorry! Capacity must be between 0 and 1000.")]
        public int Capacity { get; set; }
    }

    public class VehicleSummaryDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public int AssignedCount { get; set; }
        public int Capacity { get; set; }
        public bool IsFull => AssignedCount >= Capacity;
    }
}
