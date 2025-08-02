

using AuthenticationService.Core.DataTransferObjects;

namespace AuthenticationService.Core.Abstractions
{
    public interface IAccountService
    {
        Task<AccountDTO> GetAccountByEmailAsync(string email);
        Task<AccountDTO> GetAccountByIdAsync(int id);
        Task<int> CreateAccountAsync(AccountDTO dto);
        Task<int> RemoveAccountAsync(AccountDTO dto);
        Task<bool> CheckUserPassword(AccountDTO dto);
    }
}
