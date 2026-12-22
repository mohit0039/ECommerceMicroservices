namespace PaymentService.Models
{
    public class ProcessedMessage
    {
        public int Id { get; set; }

        public Guid EventId { get; set; }

        public string EventType { get; set; } = string.Empty;

        public DateTime ProcessedOnUtc { get; set; } = DateTime.UtcNow;
    }
}
