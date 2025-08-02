

using AuthenticationService.Core.DataTransferObjects;
using AuthenticationService.CQS.Queries.RefreshTokenQueries;
using AuthenticationService.DataBase;
using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AuthenticationService.CQS.Handlers.QueryHandlers.RefreshTokenQueryHandlers
{
    public class GetRefreshTokenByTokenQueryHandler : IRequestHandler<GetRefreshTokenByTokenQuery, RefreshTokenDTO>
    {
        private readonly AuthenticationContext context;
        private readonly IMapper mapper;

        public GetRefreshTokenByTokenQueryHandler(AuthenticationContext context, IMapper mapper)
        {
            this.context = context;
            this.mapper = mapper;
        }

        public async Task<RefreshTokenDTO> Handle(GetRefreshTokenByTokenQuery request, CancellationToken cancellationToken)
        {
            var ent = await context.RefreshTokens.AsNoTracking().FirstOrDefaultAsync(x => x.Token.Equals(request.Token), cancellationToken);
            return mapper.Map<RefreshTokenDTO>(ent);
        }
    }
}
