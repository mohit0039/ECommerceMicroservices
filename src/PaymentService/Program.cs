using Azure.Messaging.ServiceBus;
using Microsoft.EntityFrameworkCore;
using PaymentService.BackgroundServices;
using PaymentService.Data;

namespace PaymentService
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            builder.Services.AddDbContext<PaymentsDbContext>(options =>
                options.UseSqlServer(
                    builder.Configuration.GetConnectionString("PaymentsDb")));

            var serviceBusConnectionString = builder.Configuration["ServiceBus:ConnectionString"];

            if(string.IsNullOrWhiteSpace(serviceBusConnectionString))
            {
                throw new InvalidOperationException("Service Bus connection string is not configured.");
            }

            var queueName = builder.Configuration["ServiceBus:QueueName"];

            if(string.IsNullOrWhiteSpace(queueName))
            {
                throw new InvalidOperationException("Service Bus queue name is not configured.");
            }

            builder.Services.AddSingleton(new ServiceBusClient(serviceBusConnectionString));

            builder.Services.AddHostedService<OrderCreatedConsumer>();
            var app = builder.Build();

            if(app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            // Configure the HTTP request pipeline.

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
