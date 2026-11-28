
var builder = WebApplication.CreateBuilder(args);

var app = builder.Build();

app.MapGet("/", () => "Inventory Service is running.");

app.MapGet("/api/inventory", () =>
{
    var inventory = new[]
    {
        new { ProductId = 1, ProductName = "Keyboard", Stock = 25 },
        new { ProductId = 2, ProductName = "Mouse", Stock = 40 },
        new { ProductId = 3, ProductName = "Monitor", Stock = 10 }
    };

    return Results.Ok(inventory);
});

app.Run();
