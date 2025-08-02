using AuthenticationService.Core.Abstractions;
using MassTransit;
using SharedModels.Contracts;

namespace AuthenticationService.Consumers
{
    public class UserDeletedConsumer : IConsumer<UserDeleted>
    {
        private readonly IAccountService accountService;

        public UserDeletedConsumer(IAccountService accountService)
        {
            this.accountService = accountService;
        }

        public async Task Consume(ConsumeContext<UserDeleted> context)
        {

            var msg = context.Message;
             
            var accountDTO = await accountService.GetAccountByIdAsync(msg.AccountId);

            await accountService.RemoveAccountAsync(accountDTO);

        }
    }
}
