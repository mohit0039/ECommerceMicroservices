using Microsoft.EntityFrameworkCore;
using InventoryService.Data;


var builder = WebApplication.CreateBuilder(args);

var inventoryConnectionString =
    builder.Configuration.GetConnectionString("InventoryDb");

if (string.IsNullOrWhiteSpace(inventoryConnectionString))
{
    throw new InvalidOperationException(
        "InventoryDb connection string is missing.");
}

builder.Services.AddDbContext<InventoryDbContext>(options =>
    options.UseSqlServer(inventoryConnectionString));

// Register controllers
builder.Services.AddControllers();

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapControllers();

app.MapGet("/", () => "Inventory Service is running.");

app.Run();