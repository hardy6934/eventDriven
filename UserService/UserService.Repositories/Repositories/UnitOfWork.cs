

using Microsoft.EntityFrameworkCore.Storage;
using UserService.Abstractions.PersistenceAbstractions;
using UserService.DataBase;
using UserService.DataBase.Entities;

namespace UserService.Repositories.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {

        private readonly UserServiceContext context;

        public IRepository<User> Users { get; } 

        public UnitOfWork(UserServiceContext context, IRepository<User> users)
        {
            this.context = context;
            Users = users; 
        }


        public async Task<int> Commit()
        {
            return await context.SaveChangesAsync();
        }


        //Transactions
        public async Task<IDbContextTransaction> BeginTransactionAsync()
        {
            return await context.Database.BeginTransactionAsync();
        }
         
    }
}
