

using RabbitMQ.Client;

namespace AuthenticationService.Messaging.RabbitMq
{
    public interface IRabbitMqConnectionFactory
    {
        Task<IConnection> CreateConnectionAsync();
    }
}
