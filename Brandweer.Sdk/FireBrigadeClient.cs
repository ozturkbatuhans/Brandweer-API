using System.Net.Http.Json;

namespace Brandweer.Sdk
{
    public class FireBrigadeClient
    {
        private static readonly HttpClient _http = new();
        private readonly string _base;

        public FireBrigadeClient(string baseUrl)
        {
            _base = baseUrl.TrimEnd('/');
        }

        // VEHICLES
        public async Task<List<VehicleSummaryDto>?> GetVehicleSummaryAsync()
        {
            try
            {
                var response = await _http.GetAsync($"{_base}/api/vehicles/summary");
                response.EnsureSuccessStatusCode();
                return await response.Content.ReadFromJsonAsync<List<VehicleSummaryDto>>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Error] Vehicle summary fetch failed: {ex.Message}");
                return null;
            }
        }

        public async Task AssignEmployeeAsync(int vehicleId, int employeeId)
        {
            var url = $"{_base}/api/vehicles/{vehicleId}/assign/{employeeId}";
            try
            {
                var res = await _http.PostAsync(url, null);
                if (res.StatusCode == System.Net.HttpStatusCode.NotFound)
                {
                    Console.WriteLine($"[Warning] Vehicle or Employee not found. ({vehicleId}, {employeeId})");
                    return;
                }
                res.EnsureSuccessStatusCode();
                Console.WriteLine($"[Info] Employee {employeeId} assigned to Vehicle {vehicleId}.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Error] Assign failed: {ex.Message}");
            }
        }

        public async Task RemoveEmployeeAsync(int vehicleId, int employeeId)
        {
            var url = $"{_base}/api/vehicles/{vehicleId}/remove/{employeeId}";
            try
            {
                var res = await _http.DeleteAsync(url);
                if (res.StatusCode == System.Net.HttpStatusCode.NotFound)
                {
                    Console.WriteLine($"[Warning] Could not remove — not found ({vehicleId}, {employeeId})");
                    return;
                }
                res.EnsureSuccessStatusCode();
                Console.WriteLine($"[Info] Employee {employeeId} removed from Vehicle {vehicleId}.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Error] Remove failed: {ex.Message}");
            }
        }

        // EMPLOYEES
        public async Task<List<EmployeeDto>?> GetEmployeesAsync()
        {
            try
            {
                var response = await _http.GetAsync($"{_base}/api/employees");
                response.EnsureSuccessStatusCode();
                return await response.Content.ReadFromJsonAsync<List<EmployeeDto>>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Error] Employee fetch failed: {ex.Message}");
                return null;
            }
        }
    }

    // DTO MODELS 
    public class VehicleSummaryDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public int AssignedCount { get; set; }
        public int Capacity { get; set; }
        public bool IsFull { get; set; }
    }

    public class VehicleDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string Description { get; set; } = "";
        public int Capacity { get; set; }
    }

    public class EmployeeDto
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = "";
        public string LastName { get; set; } = "";
    }
}
