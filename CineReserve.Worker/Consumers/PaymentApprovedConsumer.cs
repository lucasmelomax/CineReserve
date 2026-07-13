using System.Text;
using System.Text.Json;
using CineReserve.Application.DTOs;
using CineReserve.Application.Interfaces.TicketsGeneration;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace CineReserve.Worker.Consumers
{
    public class PaymentApprovedConsumer : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly ConnectionFactory _factory;

        public PaymentApprovedConsumer(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;

            _factory = new ConnectionFactory
            {
                HostName = "localhost",
                Port = 5672,
                UserName = "guest",
                Password = "guest",
                VirtualHost = "/",
                AutomaticRecoveryEnabled = true
            };
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            await using var connection = await _factory.CreateConnectionAsync();
            await using var channel = await connection.CreateChannelAsync();

            await channel.ExchangeDeclareAsync(
                exchange: "cinema.events",
                type: ExchangeType.Direct,
                durable: true);

            await channel.QueueDeclareAsync(
                queue: "ticket-generation.queue",
                durable: true,
                exclusive: false,
                autoDelete: false);

            await channel.QueueBindAsync(
                queue: "ticket-generation.queue",
                exchange: "cinema.events",
                routingKey: "payment.approved");

            var consumer = new AsyncEventingBasicConsumer(channel);

            consumer.ReceivedAsync += async (_, ea) =>
            {
                try
                {
                    var json = Encoding.UTF8.GetString(ea.Body.ToArray());

                    var message = JsonSerializer.Deserialize<PaymentApprovedEvent>(json);

                    if (message is null)
                    {
                        await channel.BasicAckAsync(ea.DeliveryTag, false);
                        return;
                    }

                    using var scope = _serviceProvider.CreateScope();

                    var ticketGenerationService =
                        scope.ServiceProvider.GetRequiredService<ITicketGenerationService>();

                    await ticketGenerationService.GenerateAsync(message.OrderId);

                    await channel.BasicAckAsync(ea.DeliveryTag, false);
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex);

                    await channel.BasicNackAsync(
                        ea.DeliveryTag,
                        false,
                        requeue: false);
                }
            };

            await channel.BasicConsumeAsync(
                queue: "ticket-generation.queue",
                autoAck: false,
                consumer: consumer);

            await Task.Delay(Timeout.Infinite, stoppingToken);
        }
    }
}