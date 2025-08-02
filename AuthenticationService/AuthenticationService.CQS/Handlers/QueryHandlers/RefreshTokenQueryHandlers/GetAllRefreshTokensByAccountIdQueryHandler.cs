

using AuthenticationService.Core.DataTransferObjects;
using AuthenticationService.CQS.Queries.RefreshTokenQueries;
using AuthenticationService.DataBase;
using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AuthenticationService.CQS.Handlers.QueryHandlers.RefreshTokenQueryHandlers
{
    public class GetAllRefreshTokensByAccountIdQueryHandler : IRequestHandler<GetAllRefreshTokensByAccountIdQuery, List<RefreshTokenDTO>>
    {
        private readonly AuthenticationContext context;
        private readonly IMapper mapper;

        public GetAllRefreshTokensByAccountIdQueryHandler(AuthenticationContext context, IMapper mapper)
        {
            this.context = context;
            this.mapper = mapper;
        }

        public async Task<List<RefreshTokenDTO>> Handle(GetAllRefreshTokensByAccountIdQuery request, CancellationToken cancellationToken)
        {
            var entities = await context.RefreshTokens.Where(x => x.AccountId.Equals(request.AccountId)).ToListAsync(cancellationToken);
            return entities.Select(mapper.Map<RefreshTokenDTO>).ToList();
        }
    }
}
