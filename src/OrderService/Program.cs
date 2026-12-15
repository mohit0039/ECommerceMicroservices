using Azure.Messaging.ServiceBus;
using Microsoft.EntityFrameworkCore;
using OrderService.BackgroundServices;
using OrderService.Data;
using OrderService.Messaging;
using Polly.CircuitBreaker;
using Polly.Timeout;


var builder = WebApplication.CreateBuilder(args);

var serviceBusConnectionString =
    builder.Configuration.GetConnectionString("ServiceBus");

if (string.IsNullOrWhiteSpace(serviceBusConnectionString))
{
    throw new InvalidOperationException(
        "ServiceBus connection string is missing.");
}

builder.Services.AddHostedService<OutboxBackgroundService>();

builder.Services.AddSingleton(
    new ServiceBusClient(serviceBusConnectionString));

builder.Services.AddSingleton<OrderEventPublisher>();

//builder.Services.AddHttpClient();
var inventoryUrl = builder.Configuration["InventoryUrl"];

if (string.IsNullOrWhiteSpace(inventoryUrl))
{
    throw new InvalidOperationException(
        "InventoryUrl configuration is missing.");
}

builder.Services.AddHttpClient("InventoryService", client =>
{
    client.BaseAddress = new Uri(inventoryUrl);
}).AddStandardResilienceHandler();


var ordersConnectionString =
    builder.Configuration.GetConnectionString("OrdersDb");

if (string.IsNullOrWhiteSpace(ordersConnectionString))
{
    throw new InvalidOperationException(
        "OrdersDb connection string is missing.");
}

builder.Services.AddDbContext<OrdersDbContext>(options =>
    options.UseSqlServer(ordersConnectionString));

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
    IHttpClientFactory httpClientFactory) =>
{
    var client = httpClientFactory.CreateClient("InventoryService");

    try
    {
        var inventory = await client.GetFromJsonAsync<object>(
            "/api/inventory");

        return Results.Ok(inventory);
    }
    catch (BrokenCircuitException)
    {
        return Results.Problem(
            "Inventory Service is temporarily unavailable. Please try again later.",
            statusCode: StatusCodes.Status503ServiceUnavailable);
    }
    catch (TimeoutRejectedException)
    {
        return Results.Problem(
            "Inventory Service request timed out.",
            statusCode: StatusCodes.Status504GatewayTimeout);
    }
    catch (HttpRequestException)
    {
        return Results.Problem(
            "Unable to communicate with Inventory Service.",
            statusCode: 502);
    }
});

app.Run();
