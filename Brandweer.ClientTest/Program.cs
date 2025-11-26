using Brandweer.Sdk;

var api = new FireBrigadeClient("https://localhost:7006");

// Dashboard snapshot
Console.WriteLine("Summary:");
var summary = await api.GetVehicleSummaryAsync();
foreach (var v in summary!)
    Console.WriteLine($"{v.Name} - {v.AssignedCount}/{v.Capacity} (Full: {v.IsFull})");


var employees = await api.GetEmployeesAsync();
var firstEmpId = employees!.First().Id;

// Assign + Remove
Console.WriteLine($"\nAssigning {firstEmpId} to vehicle 1...");
await api.AssignEmployeeAsync(1, firstEmpId);

Console.WriteLine($"\nRemoving {firstEmpId} from vehicle 1...");
await api.RemoveEmployeeAsync(1, firstEmpId);

// After snapshot
summary = await api.GetVehicleSummaryAsync();
Console.WriteLine("\nAfter:");
foreach (var v in summary!)
    Console.WriteLine($"{v.Name} - {v.AssignedCount}/{v.Capacity} (Full: {v.IsFull})");


Console.WriteLine("\nPress ENTER to exit...");
Console.ReadLine();
