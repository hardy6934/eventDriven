

using AuthenticationService.Core.DataTransferObjects;
using MediatR;

namespace AuthenticationService.CQS.Queries.AccountQueries
{
    public class GetAccountByEmailQuery : IRequest<AccountDTO>
    {
        public string Email { get; set; }
    }
}
