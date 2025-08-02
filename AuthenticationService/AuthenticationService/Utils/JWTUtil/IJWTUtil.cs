using AuthenticationService.Core.DataTransferObjects;
using AuthenticationService.Models.ResponseModels;

namespace AuthenticationService.Utils.JWTUtil
{
    public interface IJWTUtil
    {
        Task<TokenResponseModel> GenerateTokenAsync(AccountDTO dto);
    }
}
