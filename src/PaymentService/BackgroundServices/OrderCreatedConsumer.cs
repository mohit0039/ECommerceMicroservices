using Azure.Messaging.ServiceBus;
using Microsoft.EntityFrameworkCore;
using PaymentService.Contracts;
using PaymentService.Data;
using PaymentService.Models;
using System.Text.Json;

namespace PaymentService.BackgroundServices
{
    public class OrderCreatedConsumer : BackgroundService
    {
        private readonly ServiceBusProcessor _processor;
        private readonly ILogger<OrderCreatedConsumer> _logger;
        private readonly IServiceScopeFactory _scopeFactory;

        public OrderCreatedConsumer(ServiceBusClient serviceBusClient, IConfiguration configuration, ILogger<OrderCreatedConsumer> logger, IServiceScopeFactory scopeFactory)
        {
            _logger = logger;
            _scopeFactory = scopeFactory;
            var queueName = configuration["ServiceBus:QueueName"]
                ?? throw new InvalidOperationException("Service bus queue name is not configured");

            _processor = serviceBusClient.CreateProcessor(queueName, new ServiceBusProcessorOptions
            {
                AutoCompleteMessages = false,
                MaxConcurrentCalls = 1
            });
        }
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _processor.ProcessMessageAsync += ProcessMessageAsync;
            _processor.ProcessErrorAsync += ProcessError;

            try
            {
                await _processor.StartProcessingAsync(stoppingToken);
                _logger.LogInformation("OrderCreatedConsumer started");

                await Task.Delay(Timeout.Infinite, stoppingToken);
            }
            catch (OperationCanceledException)
                when (stoppingToken.IsCancellationRequested)
            {
                _logger.LogInformation("OrderCreatedConsumer is stopping");
            }
            finally
            {
                try
                {
                    await _processor.StopProcessingAsync(CancellationToken.None);
                }
                finally
                {
                    await _processor.DisposeAsync();
                    _logger.LogInformation("OrderCreatedConsumer stopped");
                }
            }
        }

        private async Task ProcessMessageAsync(ProcessMessageEventArgs args)
        {
            OrderCreatedEvent? orderEvent;
            
            try
            {
                orderEvent = JsonSerializer.Deserialize<OrderCreatedEvent>(args.Message.Body.ToString(), 
                    new JsonSerializerOptions(JsonSerializerDefaults.Web));
            }
            catch (JsonException ex)
            {
                _logger.LogError(ex, "Invalid ordercreated event JSON. MessageId: {MessageId}", args.Message.MessageId);
                await args.DeadLetterMessageAsync(args.Message, "Invalid JSON", ex.Message, args.CancellationToken);

                return;
            }
            
            if(orderEvent is null || orderEvent.EventId == Guid.Empty ||
                orderEvent.EventType != IntegrationEventTypes.OrderCreated)
            {
                _logger.LogError("Invalid ordercreated event received. MessageId: {MessageId}", args.Message.MessageId);
                await args.DeadLetterMessageAsync(args.Message, "InvalidEvent", "Event Payload is missing required Information.", args.CancellationToken);

                return;
            }

            await using var scope = _scopeFactory.CreateAsyncScope();

            var dbContext = scope.ServiceProvider.GetRequiredService<PaymentsDbContext>();

            var alreadyProcessed = await dbContext.ProcessedMessages
                .AnyAsync(pm => pm.EventId == orderEvent.EventId, args.CancellationToken);

            if (alreadyProcessed) 
            {
                _logger.LogInformation("Duplicate event detected. EventId: {EventId}", orderEvent.EventId);
                await args.CompleteMessageAsync(args.Message, args.CancellationToken);
                return;
            }

            var processedMessage = new ProcessedMessage
            {
                EventId = orderEvent.EventId,
                EventType = orderEvent.EventType,
                ProcessedOnUtc = DateTime.UtcNow
            };

            dbContext.ProcessedMessages.Add(processedMessage);

            try
            {
                await dbContext.SaveChangesAsync(args.CancellationToken);
            }
            catch (DbUpdateException ex) when (IsUniqueConstraintViolation(ex))
            {
                //Another concurrent event may have inserted the event id. Hence verifying using same context
                var eventExists = await dbContext.ProcessedMessages
                    .AnyAsync(pm => pm.EventId == orderEvent.EventId, args.CancellationToken);

                if (!eventExists) 
                {
                    throw;
                }

                _logger.LogInformation("Duplicate event detected through unique constraint. EventId: {EventId}", orderEvent.EventId);
            }

            await args.CompleteMessageAsync(args.Message, args.CancellationToken);

            _logger.LogInformation(
            "OrderCreated event processed. EventId: {EventId}, OrderId: {OrderId}, ProductId: {ProductId}, Quantity: {Quantity}",
            orderEvent.EventId,
            orderEvent.OrderId,
            orderEvent.ProductId,
            orderEvent.Quantity);

        }

        private Task ProcessError(ProcessErrorEventArgs args)
        {
            _logger.LogError(args.Exception,"Service Bus processing error. Entity: {EntityPath}, Source: {ErrorSource}",
                args.EntityPath, args.ErrorSource);

            return Task.CompletedTask;
        }

        private static bool IsUniqueConstraintViolation(DbUpdateException exception)
        {
            for (Exception? current = exception; current is not null; current = current.InnerException)
            {
                if (current is Microsoft.Data.SqlClient.SqlException sqlException &&
                    (sqlException.Number == 2601 || sqlException.Number == 2627))
                {
                    return true;
                }
            }

            return false;
        }
    }
}
