using PaymentService.Enums;

namespace PaymentService.Contracts
{
    public class OrderCreatedEvent
    {
        public Guid EventId { get; set; }

        public string EventType { get; set; } = string.Empty;

        public int OrderId { get; set; }

        public int ProductId { get; set; }

        public int Quantity { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}
