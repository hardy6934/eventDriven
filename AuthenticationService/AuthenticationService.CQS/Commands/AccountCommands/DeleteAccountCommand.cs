using AuthenticationService.Core.DataTransferObjects;
using MediatR; 

namespace AuthenticationService.CQS.Commands.AccountCommands
{
    public class DeleteAccountCommand : IRequest<int>
    {
        public AccountDTO accountDTO;
    }
}
