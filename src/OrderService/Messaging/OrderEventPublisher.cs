using Azure.Messaging.ServiceBus;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using System.Text.Json;

namespace OrderService.Messaging
{

    public class OrderEventPublisher
    {
        private readonly ServiceBusClient _client;

        public OrderEventPublisher(ServiceBusClient client)
        {
            _client = client;
        }

        public async Task PublishAsync(string queueName, Guid messageId, string eventType, string content, CancellationToken cancellationToken)
        {
            await using var sender = _client.CreateSender(queueName);

            var message = new ServiceBusMessage(content)
            {
                MessageId = messageId.ToString(),
                ContentType = "application/json",
                Subject = eventType
            };

            await sender.SendMessageAsync(message, cancellationToken);
        }
    }
}
