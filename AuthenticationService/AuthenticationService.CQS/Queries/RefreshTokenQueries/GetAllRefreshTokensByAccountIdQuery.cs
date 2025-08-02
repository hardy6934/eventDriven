

using AuthenticationService.Core.DataTransferObjects;
using MediatR;

namespace AuthenticationService.CQS.Queries.RefreshTokenQueries
{
    public class GetAllRefreshTokensByAccountIdQuery : IRequest<List<RefreshTokenDTO>>
    {
        public int AccountId { get; set; }
    }
}
