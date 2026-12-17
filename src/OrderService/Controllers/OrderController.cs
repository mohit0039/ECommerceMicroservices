using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OrderService.Data;
using OrderService.DTO;
using OrderService.Enums;
using OrderService.Messaging;
using OrderService.Models;

namespace OrderService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderController : ControllerBase
    {
        private readonly OrdersDbContext _context;

        public OrderController(OrdersDbContext context)
        {
            _context = context;
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetOrderById(int id)
        {
            var order = await _context.Orders.FindAsync(id);

            if (order is null)
                return NotFound("Order not found.");

            return Ok(order);
        }


        [HttpPost]
        public async Task<IActionResult> CreateOrder([FromBody] CreateOrderRequest request)
        {
            await using var transaction =
                await _context.Database.BeginTransactionAsync();

            var order = new Order
            {
                ProductId = request.ProductId,
                Quantity = request.Quantity,
                CreatedAt = DateTime.UtcNow
            };

            _context.Orders.Add(order);

            await _context.SaveChangesAsync();

            var eventId = Guid.NewGuid();

            var orderEvent = new
            {
                EventId = eventId,
                EventType = IntegrationEventTypes.OrderCreated,
                OrderId = order.Id,
                order.ProductId,
                order.Quantity,
                order.CreatedAt
            };

            var outboxMessage = new OutboxMessage
            {
                Id = eventId,
                Type = OutboxEventType.OrderCreated,
                Content = System.Text.Json.JsonSerializer.Serialize(orderEvent),
                OccurredOnUtc = DateTime.UtcNow
            };

            _context.OutboxMessages.Add(outboxMessage);

            await _context.SaveChangesAsync();

            await transaction.CommitAsync();

            return CreatedAtAction(
                nameof(GetOrderById),
                new { id = order.Id },
                order);
        }



    }
}
