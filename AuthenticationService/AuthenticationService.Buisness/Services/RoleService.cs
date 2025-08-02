using AuthenticationService.Core.Abstractions;
using AuthenticationService.Core.DataTransferObjects;
using AuthenticationService.CQS.Queries.RoleQueries;
using AutoMapper;
using MediatR;

namespace AuthenticationService.Buisness.Services
{
    public class RoleService : IRoleService
    {
        private readonly IMapper mapper;
        private readonly IMediator mediator;

        public RoleService(IMapper mapper, IMediator mediator)
        {
            this.mapper = mapper;
            this.mediator = mediator;
        }

        public async Task<RoleDTO> GetRoleByRoleName(string roleName)
        {
            var dto = await mediator.Send(new GetRoleByRoleNameQuery()
            {
                RoleName = roleName
            });
            return dto;
        }
    }
}
