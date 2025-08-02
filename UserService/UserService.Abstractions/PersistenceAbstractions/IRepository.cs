 
using System.Linq.Expressions;
using UserService.DataBase.Entities;

namespace UserService.Abstractions.PersistenceAbstractions
{
    public interface IRepository<T> where T : IBaseEntity
    { 


        //READ
        Task<T?> GetByIdAsync(int id);

        Task<IEnumerable<T>> GetAllAsync();

        IQueryable<T> Get();

        IQueryable<T> Get(int skip, int take, Expression<Func<T, bool>>? searchExpression);

        Task<IEnumerable<T>> GetSkipTakeAsync(int skip, int take, Expression<Func<T, bool>>? searchExpression, params Expression<Func<T, object>>[] includes);

        Task<int> GetCountAsync();

        Task<int> GetCountAsync(Expression<Func<T, bool>> searchExpression);

        IQueryable<T> FindBy(Expression<Func<T, bool>> searchExpression,
            params Expression<Func<T, object>>[] includes);

        //CREATE
        Task AddAsync(T entity);

        Task AddRangeAsync(IEnumerable<T> entities);

        //UPDATE
        void Update(T entity);

        void UpdateRange(IEnumerable<T> entity);

        //Task PatchAsync(int id, List<PatchModel> patchData);
        Task PatchMultipleAsync(List<int> ids, string propertyName, object propertyValue);

        //DELETE
        void Remove(T entity);

        void RemoveRange(IEnumerable<T> entity);

    }
}
