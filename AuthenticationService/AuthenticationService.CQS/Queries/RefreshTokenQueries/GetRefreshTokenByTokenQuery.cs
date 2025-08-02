
using AuthenticationService.Core.DataTransferObjects;
using MediatR;

namespace AuthenticationService.CQS.Queries.RefreshTokenQueries
{
    public class GetRefreshTokenByTokenQuery : IRequest<RefreshTokenDTO>
    {
        public Guid Token { get; set; }
    }
}
