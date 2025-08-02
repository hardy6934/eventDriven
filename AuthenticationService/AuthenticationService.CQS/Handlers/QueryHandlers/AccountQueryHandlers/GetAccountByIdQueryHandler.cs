

using AuthenticationService.Core.DataTransferObjects;
using AuthenticationService.CQS.Queries.AccountQueries;
using AuthenticationService.DataBase;
using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AuthenticationService.CQS.Handlers.QueryHandlers.AccountQueryHandlers
{
    class GetAccountByIdQueryHandler : IRequestHandler<GetAccountByIdQuery, AccountDTO>
    {
        private readonly AuthenticationContext context;
        private readonly IMapper mapper;

        public GetAccountByIdQueryHandler(AuthenticationContext context, IMapper mapper)
        {
            this.context = context;
            this.mapper = mapper;
        }

        public async Task<AccountDTO> Handle(GetAccountByIdQuery request, CancellationToken cancellationToken)
        {
            var ent = await context.Accounts.AsNoTracking()
                 .Where(x => x.Id.Equals(request.Id)).Include(x => x.Role).FirstOrDefaultAsync(cancellationToken); 
            return mapper.Map<AccountDTO>(ent);
        }
    }
}
