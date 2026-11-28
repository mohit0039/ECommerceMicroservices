
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddHttpClient();

var app = builder.Build();

app.MapGet("/", () => "Order Service is running.");

app.MapGet("/api/orders", () =>
{
    var orders = new[]
    {
        new { OrderId = 101, ProductId = 1, Quantity = 2 },
        new { OrderId = 102, ProductId = 3, Quantity = 1 }
    };

    return Results.Ok(orders);
});

app.MapGet("/api/orders/inventory", async (
    IHttpClientFactory httpClientFactory,
    IConfiguration configuration) =>
{
    var inventoryUrl = configuration["InventoryUrl"];

    var client = httpClientFactory.CreateClient();

    try
    {
        var inventory = await client.GetFromJsonAsync<object>(
            $"{inventoryUrl}/api/inventory");

        return Results.Ok(inventory);
    }
    catch (HttpRequestException)
    {
        return Results.Problem(
            "Unable to communicate with Inventory Service.",
            statusCode: 502);
    }
});

app.Run();
