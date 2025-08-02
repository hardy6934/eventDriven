using AuthenticationService.Core.DataTransferObjects;
using AuthenticationService.CQS.Queries.RoleQueries;
using AuthenticationService.DataBase;
using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore; 

namespace AuthenticationService.CQS.Handlers.QueryHandlers.RoleQueryHandlers
{ 
    public class GetRoleByRoleNameQueryHandler : IRequestHandler<GetRoleByRoleNameQuery, RoleDTO>
    {
        private readonly AuthenticationContext context;
        private readonly IMapper mapper;

        public GetRoleByRoleNameQueryHandler(AuthenticationContext context, IMapper mapper)
        {
            this.context = context;
            this.mapper = mapper;
        }

        public async Task<RoleDTO> Handle(GetRoleByRoleNameQuery request, CancellationToken cancellationToken)
        {
            var ent = await context.Roles.AsNoTracking().FirstOrDefaultAsync(x => x.Name.Equals(request.RoleName), cancellationToken);
            return mapper.Map<RoleDTO>(ent);
        }
    }
}
