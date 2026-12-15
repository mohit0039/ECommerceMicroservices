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
        private readonly OrderEventPublisher _eventPublisher;

        public OrderController(OrdersDbContext context, OrderEventPublisher eventPublisher)
        {
            _context = context;
            _eventPublisher = eventPublisher;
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

            var orderEvent = new
            {
                EventId = Guid.NewGuid(),
                EventType = OutboxEventType.OrderCancelled,
                OrderId = order.Id,
                order.ProductId,
                order.Quantity,
                order.CreatedAt
            };

            var outboxMessage = new OutboxMessage
            {
                Id = Guid.NewGuid(),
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
