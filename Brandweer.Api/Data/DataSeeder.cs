using Brandweer.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Brandweer.Api.Data
{
    public static class DataSeeder
    {
        public static async Task SeedAsync(AppDbContext db)
        {
            if (await db.Vehicles.AnyAsync() || await db.Employees.AnyAsync()) return;

            var vehicles = new List<Vehicle>
            {
                new Vehicle { Name = "Fire Engine", Description = "Primary vehicle used to transport firefighters and equipment to the scene.", Capacity = 6 },
                new Vehicle { Name = "Aerial Ladder Truck", Description = "Vehicle equipped with a telescopic ladder for reaching high places.", Capacity = 4 },
                new Vehicle { Name = "Water Tanker", Description = "Vehicle that transports large amounts of water to fire scenes.", Capacity = 2 },
                new Vehicle { Name = "Rescue Vehicle", Description = "Vehicle designed for technical rescues, such as extrications.", Capacity = 5 },
                new Vehicle { Name = "Command Vehicle", Description = "Vehicle used by fire officers for managing and coordinating fire scenes.", Capacity = 3 }
            };

            var employees = new List<Employee>
            {
                new Employee { FirstName = "John", LastName = "Smith" },
                new Employee { FirstName = "Emily", LastName = "Johnson" },
                new Employee { FirstName = "Michael", LastName = "Williams" },
                new Employee { FirstName = "Sarah", LastName = "Brown" },
                new Employee { FirstName = "David", LastName = "Jones" },
                new Employee { FirstName = "Laura", LastName = "Miller" },
                new Employee { FirstName = "James", LastName = "Davis" },
                new Employee { FirstName = "Linda", LastName = "Garcia" },
                new Employee { FirstName = "Robert", LastName = "Martinez" },
                new Employee { FirstName = "Sophia", LastName = "Wilson" }
            };

            await db.Vehicles.AddRangeAsync(vehicles);
            await db.Employees.AddRangeAsync(employees);
            await db.SaveChangesAsync();
        }
    }
}
