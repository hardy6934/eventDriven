using AuthenticationService.Core.DataTransferObjects;
using MediatR; 

namespace AuthenticationService.CQS.Commands.RefreshTokenCommands
{ 
    public class RemoveRangeRefreshTokensCommand : IRequest<int>
    {
        public List<RefreshTokenDTO> refreshTokenDTOs { get; set; }
    }
}
