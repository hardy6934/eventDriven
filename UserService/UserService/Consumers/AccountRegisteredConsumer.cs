using AutoMapper;
using MassTransit;
using SharedModels.Contracts;
using UserService.Abstractions.PersistenceAbstractions;
using UserService.Core.Abstractions;
using UserService.Core.DTOs;
using UserService.DataBase.Entities;

namespace UserService.Consumers
{
    public class AccountRegisteredConsumer : IConsumer<AccountRegistered>
    {
        private readonly IUserService userService;

        public AccountRegisteredConsumer(IUserService userService)
        {
            this.userService = userService;
        } 

        public async Task Consume(ConsumeContext<AccountRegistered> context)
        {

            var msg = context.Message;
            //Console.WriteLine($"[Catalog] New user registered: {msg.AccountId}, {msg.Email}, At {msg.RegisteredAtUtc}" +
            //    $"________________________________________________________________________________________");

            if (string.IsNullOrEmpty(msg.Email) || msg.AccountId <= 0)
                throw new ArgumentException("Invalid message data");

            var userDTO = new UserDTO
            {
                Email = msg.Email,
                AccountId = msg.AccountId

            };
            await userService.CreateUserAsync(userDTO);

        }
    }
}
