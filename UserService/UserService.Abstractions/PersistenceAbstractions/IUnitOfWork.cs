
using Microsoft.EntityFrameworkCore.Storage;
using UserService.DataBase.Entities;

namespace UserService.Abstractions.PersistenceAbstractions
{
    public interface IUnitOfWork
    {
        IRepository<User> Users { get; } 

        Task<int> Commit();

        //Transactions
        Task<IDbContextTransaction> BeginTransactionAsync();
    }
}
