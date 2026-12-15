using OrderService.Enums;

namespace OrderService.Models
{
    public class OutboxMessage
    {
        public Guid Id { get; set; }

        public OutboxEventType Type { get; set; }

        public string Content { get; set; } = string.Empty;

        public DateTime OccurredOnUtc { get; set; }

        public DateTime? ProcessedOnUtc { get; set; }

        public string? Error { get; set; }
    }
}
