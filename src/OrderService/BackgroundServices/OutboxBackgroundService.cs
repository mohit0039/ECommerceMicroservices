using Microsoft.EntityFrameworkCore;
using OrderService.Data;
using OrderService.Enums;
using OrderService.Messaging;

namespace OrderService.BackgroundServices;

public class OutboxBackgroundService : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly OrderEventPublisher _eventPublisher;
    private readonly ILogger<OutboxBackgroundService> _logger;
    
    public OutboxBackgroundService(
        IServiceScopeFactory scopeFactory,
        OrderEventPublisher eventPublisher,
        ILogger<OutboxBackgroundService> logger)
    {
        _scopeFactory = scopeFactory;
        _eventPublisher = eventPublisher;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Outbox background service started.");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await ProcessOutboxMessagesAsync(stoppingToken);
            }
            catch (OperationCanceledException)
                when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing Outbox messages.");
            }

            try
            {
                await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);
            }
            catch (OperationCanceledException)
                when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
        }

        _logger.LogInformation("Outbox background service stopped.");
    }

    private async Task ProcessOutboxMessagesAsync(
        CancellationToken cancellationToken)
    {
        using var scope = _scopeFactory.CreateScope();

        var dbContext = scope.ServiceProvider
            .GetRequiredService<OrdersDbContext>();

        var messages = await dbContext.OutboxMessages
            .Where(x => x.ProcessedOnUtc == null)
            .OrderBy(x => x.OccurredOnUtc)
            .Take(10)
            .ToListAsync(cancellationToken);

        if (messages.Count == 0)
            return;

        foreach (var message in messages)
        {
            try
            {
                var eventType = GetIntegrationEventName(message.Type);

                await _eventPublisher.PublishAsync(
                    "orders",
                    message.Id,
                    eventType,
                    message.Content,
                    cancellationToken);

                message.ProcessedOnUtc = DateTime.UtcNow;
                message.Error = null;

                await dbContext.SaveChangesAsync(cancellationToken);

                _logger.LogInformation(
                    "Published Outbox message {MessageId} with event type {EventType}",
                    message.Id,
                    eventType);
            }
            catch (OperationCanceledException)
                when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception ex)
            {
                message.Error = ex.Message;

                await dbContext.SaveChangesAsync(cancellationToken);

                _logger.LogError(
                    ex,
                    "Failed to publish Outbox message {MessageId}",
                    message.Id);
            }
        }
    }

    private static string GetIntegrationEventName(OutboxEventType eventType)
    {
        return eventType switch
        {
            OutboxEventType.OrderCreated =>
                IntegrationEventTypes.OrderCreated,

            OutboxEventType.OrderCancelled =>
                IntegrationEventTypes.OrderCancelled,

            _ => throw new NotSupportedException(
                $"Unsupported Outbox event type: {eventType}")
        };
    }
}