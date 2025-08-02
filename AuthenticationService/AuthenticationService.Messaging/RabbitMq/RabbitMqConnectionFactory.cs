

using Microsoft.Extensions.Configuration;
using RabbitMQ.Client;

namespace AuthenticationService.Messaging.RabbitMq
{
    public class RabbitMqConnectionFactory : IRabbitMqConnectionFactory
    {
        private readonly ConnectionFactory _factory;

        public RabbitMqConnectionFactory(IConfiguration configuration)
        {
            _factory = new ConnectionFactory
            {
                HostName = configuration["RabbitMq:Host"] ?? "rabbitmq",
                UserName = configuration["RabbitMq:User"] ?? "guest",
                Password = configuration["RabbitMq:Pass"] ?? "guest"
            };
        }

        public async Task<IConnection> CreateConnectionAsync()
        {
            return await _factory.CreateConnectionAsync();
        }
         
    }
}
