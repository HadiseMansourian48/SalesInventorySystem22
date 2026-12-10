using SalesInventory.Application;
using SalesInventory.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// Register services
builder.Services.AddControllers();

builder.Services.AddApplication();

builder.Services.AddInfrastructure(builder.Configuration);

var app = builder.Build();

// Configure middleware
app.UseHttpsRedirection();

app.MapControllers();

// Health Check
app.MapGet("/health", () => Results.Ok(new
{
    Status = "Healthy",
    Application = "SalesInventorySystem"
}));

app.Run();