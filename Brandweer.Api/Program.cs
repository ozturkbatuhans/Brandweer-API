using Brandweer.Api.Data;
using Brandweer.Api.Services;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// EF Core InMemory
builder.Services.AddDbContext<AppDbContext>(opt => opt.UseInMemoryDatabase("BrandweerDb"));

// Services
builder.Services.AddScoped<IVehicleService, VehicleService>();
builder.Services.AddScoped<IEmployeeService, EmployeeService>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Global error handler
app.UseExceptionHandler(errorApp =>
{
    errorApp.Run(async context =>
    {
        var exception = context.Features.Get<IExceptionHandlerFeature>()?.Error;
        if (exception == null) return;

        var problem = new ProblemDetails
        {
            Type = "https://httpstatuses.com/400",
            Title = "Request error",
            Detail = exception.Message,
            Status = 400
        };

        if (exception is InvalidOperationException)
        {
            problem.Status = 409;
            problem.Title = "Operation not allowed";
            problem.Type = "https://httpstatuses.com/409";
        }

        context.Response.ContentType = "application/problem+json";
        context.Response.StatusCode = problem.Status ?? 400;
        await context.Response.WriteAsJsonAsync(problem);
    });
});


// Seed data on startup
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await DataSeeder.SeedAsync(db);
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.MapControllers();

app.Run();
Console.ReadLine();
