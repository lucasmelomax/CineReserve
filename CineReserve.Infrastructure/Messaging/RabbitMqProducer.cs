

using System.Text.Json;
using CineReserve.Application.Interfaces.Messaging;
using RabbitMQ.Client;

namespace CineReserve.Infrastructure.Messaging
{
    public class RabbitMqProducer : IRabbitMqProducer
    {
        private readonly RabbitMqConnection _connection;

        public RabbitMqProducer(RabbitMqConnection connection)
        {
            _connection = connection;
        }
        public async Task PublishAsync<T>(string exchange,string routingKey,T message)
        {
            await using var connection = await _connection.CreateConnectionAsync();

            await using var channel = await connection.CreateChannelAsync();


            await channel.ExchangeDeclareAsync(
                exchange,
                ExchangeType.Direct,
                durable: true,
                autoDelete: false);


            var body = JsonSerializer.SerializeToUtf8Bytes(message);


            var properties = new BasicProperties
            {
                Persistent = true,
                ContentType = "application/json"
            };


            await channel.BasicPublishAsync(
                exchange,
                routingKey,
                false,
                properties,
                body);
        }
    }
}
