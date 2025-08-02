using AuthenticationService.Core.DataTransferObjects;
using MediatR; 

namespace AuthenticationService.CQS.Queries.RoleQueries
{
    public class GetRoleByRoleNameQuery : IRequest<RoleDTO>
    {
        public string RoleName { get; set; } 

    }
}
