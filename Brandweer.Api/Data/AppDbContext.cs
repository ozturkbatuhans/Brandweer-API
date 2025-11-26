using Brandweer.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Brandweer.Api.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Vehicle> Vehicles => Set<Vehicle>();
        public DbSet<Employee> Employees => Set<Employee>();
        public DbSet<VehicleEmployee> VehicleEmployees => Set<VehicleEmployee>();

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<VehicleEmployee>()
                .HasKey(ve => new { ve.VehicleId, ve.EmployeeId });

            modelBuilder.Entity<VehicleEmployee>()
                .HasOne(ve => ve.Vehicle)
                .WithMany(v => v.VehicleEmployees)
                .HasForeignKey(ve => ve.VehicleId);

            modelBuilder.Entity<VehicleEmployee>()
                .HasOne(ve => ve.Employee)
                .WithMany(e => e.VehicleEmployees)
                .HasForeignKey(ve => ve.EmployeeId);
        }
    }
}
