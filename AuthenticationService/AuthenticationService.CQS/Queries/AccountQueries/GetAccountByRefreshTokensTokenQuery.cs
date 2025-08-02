

using AuthenticationService.Core.DataTransferObjects;
using MediatR;

namespace AuthenticationService.CQS.Queries.AccountQueries
{
    public class GetAccountByRefreshTokensTokenQuery : IRequest<AccountDTO>
    {
        public Guid Token { get; set; }
    }
}
