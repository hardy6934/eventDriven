
using AuthenticationService.Core.DataTransferObjects;
using AuthenticationService.CQS.Queries.AccountQueries;
using AuthenticationService.DataBase;
using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AuthenticationService.CQS.Handlers.QueryHandlers.AccountQueryHandlers
{
    class GetAccountByRefreshTokensTokenQueryHandler : IRequestHandler<GetAccountByRefreshTokensTokenQuery, AccountDTO>
    {
        private readonly AuthenticationContext context;
        private readonly IMapper mapper;

        public GetAccountByRefreshTokensTokenQueryHandler(AuthenticationContext context, IMapper mapper)
        {
            this.context = context;
            this.mapper = mapper;
        }

        public async Task<AccountDTO> Handle(GetAccountByRefreshTokensTokenQuery request, CancellationToken cancellationToken)
        {
            var refreshToken = await context.RefreshTokens.AsNoTracking().FirstOrDefaultAsync(x => x.Token.Equals(request.Token), cancellationToken);

            if (refreshToken is not null)
            {
                var account = await context.Accounts.AsNoTracking().FirstOrDefaultAsync(x => x.Id.Equals(refreshToken.AccountId), cancellationToken);
                return mapper.Map<AccountDTO>(account);
            }
            else return null;
        }
    }
}
