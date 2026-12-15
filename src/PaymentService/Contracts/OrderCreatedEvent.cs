using PaymentService.Enums;

namespace PaymentService.Contracts
{
    public class OrderCreatedEvent
    {
        public Guid EventId { get; set; }

        public IntegrationEventType EventType { get; set; }

        public int OrderId { get; set; }

        public int ProductId { get; set; }

        public int Quantity { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}
