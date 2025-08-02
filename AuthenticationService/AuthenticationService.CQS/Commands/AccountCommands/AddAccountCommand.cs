
using AuthenticationService.Core.DataTransferObjects;
using MediatR;

namespace AuthenticationService.CQS.Commands.AccountCommands
{
    public class AddAccountCommand : IRequest<int>
    {
        public AccountDTO accountDTO;
    }
}
