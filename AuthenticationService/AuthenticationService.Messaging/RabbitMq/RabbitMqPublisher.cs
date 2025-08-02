using AuthenticationService.Core.RabbitMQ.Contracts;
using RabbitMQ.Client;
using System.Text;
using System.Text.Json;

namespace AuthenticationService.Messaging.RabbitMq
{
    public class RabbitMqPublisher
    {

        private readonly IRabbitMqConnectionFactory _connectionFactory;

        public RabbitMqPublisher(IRabbitMqConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public async Task PublishAccountRegisteredAsync(AccountRegistered account)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();
            using var channel = await connection.CreateChannelAsync();

            await channel.QueueDeclareAsync(
                queue: "account-events",
                durable: true,
                exclusive: false,
                autoDelete: false);

            var json = JsonSerializer.Serialize(account);
            var body = Encoding.UTF8.GetBytes(json);

            await channel.BasicPublishAsync(
                exchange: "",
                routingKey: "account-events",
                body: body);
        }


    }
}
