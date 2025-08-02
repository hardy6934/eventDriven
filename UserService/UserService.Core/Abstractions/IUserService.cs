

using UserService.Core.DTOs;

namespace UserService.Core.Abstractions
{
    public interface IUserService
    {
        Task<int> CreateUserAsync(UserDTO dto);
        Task<UserDTO> GetUserByIdAsNoTrackingAsync(int accountId);
        Task<int> DeleteUserAsync(UserDTO userDTO);
    }
}
