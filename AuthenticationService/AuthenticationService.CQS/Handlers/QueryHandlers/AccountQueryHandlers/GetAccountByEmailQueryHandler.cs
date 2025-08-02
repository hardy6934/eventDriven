using AuthenticationService.Core.DataTransferObjects;
using AuthenticationService.CQS.Queries.AccountQueries;
using AuthenticationService.DataBase;
using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AuthenticationService.CQS.Handlers.QueryHandlers.AccountQueryHandlers
{
    public class GetAccountByEmailQueryHandler : IRequestHandler<GetAccountByEmailQuery, AccountDTO>
    {
        private readonly AuthenticationContext context;
        private readonly IMapper mapper;

        public GetAccountByEmailQueryHandler(AuthenticationContext context, IMapper mapper)
        {
            this.context = context;
            this.mapper = mapper;
        }

        public async Task<AccountDTO> Handle(GetAccountByEmailQuery request, CancellationToken cancellationToken)
        {
            var ent = await context.Accounts.AsNoTracking()
                .Where(x => x.Email.Equals(request.Email)).Include(x => x.Role).FirstOrDefaultAsync(cancellationToken);
            return mapper.Map<AccountDTO>(ent);
        }
    }
}
