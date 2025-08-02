using AuthenticationService.Core.DataTransferObjects;
using MediatR; 

namespace AuthenticationService.CQS.Commands.RefreshTokenCommands
{
    public class AddRefreshTokenCommand : IRequest<int>
    {
        public RefreshTokenDTO refreshTokenDTO { get; set; }
    }
}
