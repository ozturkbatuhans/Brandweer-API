using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Brandweer.Api.Models
{
    public class Employee
    {
        public int Id { get; set; }

        [Required, StringLength(100)]
        public string FirstName { get; set; } = null!;

        [Required, StringLength(100)]
        public string LastName { get; set; } = null!;

        public ICollection<VehicleEmployee> VehicleEmployees { get; set; } = new List<VehicleEmployee>();
    }
}
