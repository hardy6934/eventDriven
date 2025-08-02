

namespace SharedModels.Contracts
{
    public record class AccountRegistered( 
        int AccountId, string Email, DateTime RegisteredAtUtc 
        );

}
