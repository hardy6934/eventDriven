 

namespace SharedModels.Contracts
{
    public record class UserDeleted(int Id, string Email, string? FullName,
        string? Age, int AccountId);
     

}
