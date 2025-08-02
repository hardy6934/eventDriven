

using AuthenticationService.Core.DataTransferObjects;
using MediatR;

namespace AuthenticationService.CQS.Queries.AccountQueries
{
    public class GetAccountByIdQuery : IRequest<AccountDTO>
    {
        public int Id { get; set; }
    }
}
