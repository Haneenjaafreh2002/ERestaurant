using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace MyProject.Application.Interfaces.Repositories
{
    public interface IGenericRepository<T> where T : class
    {
      
        Task<IEnumerable<T>> GetAllAsync(params Expression<Func<T, object>>[] includes);

        
        Task<IEnumerable<T>> GetAllAsync(Func<T, bool> predicate, params Expression<Func<T, object>>[] includes);
        Task<bool> AnyAsync(Expression<Func<T, bool>> predicate);

        IQueryable<T> Query();

       
        Task<T?> GetByIdAsync(int id);
      

        
        Task AddAsync(T entity);

        
        void Update(T entity);

      
        void Delete(T entity);

        Task SaveChangesAsync();
    }
}