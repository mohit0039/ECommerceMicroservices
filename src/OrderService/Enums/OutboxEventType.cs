namespace OrderService.Enums
{
    public enum OutboxEventType
    {
        OrderCreated = 1,
        OrderCancelled = 2,
        PaymentCompleted = 3
    }
}
