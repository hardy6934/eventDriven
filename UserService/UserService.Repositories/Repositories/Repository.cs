

using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using UserService.Abstractions.PersistenceAbstractions;
using UserService.DataBase;
using UserService.DataBase.Entities;

namespace UserService.Repositories.Repositories
{
    public class Repository<T> : IRepository<T> where T : class, IBaseEntity
    {
        private readonly UserServiceContext context;
        private readonly DbSet<T> DbSet;

        public Repository(UserServiceContext context)
        {
            this.context = context;
            DbSet = context.Set<T>();
        }

        public virtual async Task AddAsync(T entity)
        {
            await DbSet.AddAsync(entity);
        }

        public virtual async Task AddRangeAsync(IEnumerable<T> entities)
        {
            await DbSet.AddRangeAsync(entities);
        }

        public virtual IQueryable<T> FindBy(Expression<Func<T, bool>> searchExpression, params Expression<Func<T, object>>[] includes)
        {
            var result = DbSet.Where(searchExpression);

            if (result.Any())
            {
                result = includes.Aggregate(result, (current, include) => current.Include(include));
            }

            return result;
        }

        public virtual async Task<IEnumerable<T>> GetSkipTakeAsync(int skip, int take, Expression<Func<T, bool>>? searchExpression, params Expression<Func<T, object>>[] includes)
        {
            IQueryable<T> result;
            if (searchExpression != null)
            {
                result = DbSet.AsNoTracking().OrderByDescending(x => x.Id).Where(searchExpression).Skip(skip).Take(take);
            }
            else result = DbSet.AsNoTracking().OrderByDescending(x => x.Id).Skip(skip).Take(take);

            if (result.Any())
            {
                result = includes.Aggregate(result, (current, include) =>
                current.Include(include));
            }

            return await result.ToListAsync();
        }

        public virtual async Task<int> GetCountAsync()
        {
            var result = await DbSet.CountAsync();
            return result;
        }

        public virtual async Task<int> GetCountAsync(Expression<Func<T, bool>> searchExpression)
        {
            var result = await DbSet.Where(searchExpression).CountAsync();
            return result;
        }

        public virtual IQueryable<T> Get()
        {
            return DbSet.AsNoTracking();
        }

        public virtual IQueryable<T> Get(int skip, int take, Expression<Func<T, bool>>? searchExpression)
        {
            IQueryable<T> result;
            if (searchExpression != null)
            {
                result = DbSet.AsNoTracking().OrderByDescending(x => x.Id).Where(searchExpression).Skip(skip).Take(take);
            }
            else result = DbSet.AsNoTracking().OrderByDescending(x => x.Id).Skip(skip).Take(take);

            return result;
        }

        public virtual async Task<IEnumerable<T>> GetAllAsync()
        {
            return await DbSet.AsNoTracking().ToListAsync();
        }

        public virtual async Task<T?> GetByIdAsync(int id)
        {
            return await DbSet.FirstOrDefaultAsync(x => x.Id.Equals(id));
        }
        public virtual void Remove(T entity)
        {
            DbSet.Remove(entity);
        }

        public virtual void RemoveRange(IEnumerable<T> entity)
        {
            DbSet.RemoveRange(entity);
        }

        public virtual void Update(T entity)
        {
            DbSet.Update(entity);
        }

        public virtual void UpdateRange(IEnumerable<T> entity)
        {
            DbSet.UpdateRange(entity);
        }

        //public virtual async Task PatchAsync(int id, List<PatchModel> patchData)
        //{
        //    var model = await DbSet.FirstOrDefaultAsync(x => x.Id.Equals(id));

        //    if (model != null)
        //    {
        //        var nameValuePropertiesPairs = patchData
        //            .ToDictionary(
        //            patchData => patchData.PropertyName,
        //            patchData => patchData.PropertyValue
        //            );

        //        var dbEntityEntry = context.Entry(model);
        //        dbEntityEntry.CurrentValues.SetValues(nameValuePropertiesPairs);
        //        dbEntityEntry.State = EntityState.Modified;
        //    }
        //}

        public virtual async Task PatchMultipleAsync(List<int> ids, string propertyName, object propertyValue)
        {
            var models = await DbSet.Where(x => ids.Contains(x.Id)).ToListAsync();

            if (models.Any())
            {
                foreach (var model in models)
                {
                    var propertyInfo = model.GetType().GetProperty(propertyName);
                    if (propertyInfo != null)
                    {
                        propertyInfo.SetValue(model, Convert.ChangeType(propertyValue, propertyInfo.PropertyType));
                        context.Entry(model).State = EntityState.Modified;
                    }
                }
            }
        }
    }
}
