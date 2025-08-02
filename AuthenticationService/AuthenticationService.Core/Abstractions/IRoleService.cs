
using AuthenticationService.Core.DataTransferObjects;

namespace AuthenticationService.Core.Abstractions
{
    public interface IRoleService
    {
        Task<RoleDTO> GetRoleByRoleName(string roleName);
    }
}
