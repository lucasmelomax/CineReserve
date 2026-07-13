

namespace CineReserve.Application.Interfaces.Messaging
{
    public interface IRabbitMqProducer
    {
        Task PublishAsync<T>(string exchange, string routingKey, T message);

    }
}
