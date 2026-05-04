using System;
using System.Collections.Generic;
using System.Text;
using System.Linq.Expressions;

namespace MediConnect.Application.Interfaces
{
    public interface    IGenericRepository<T> where T : class
    {
        Task<T?> GetByIdAsync(Guid id);
        Task<IEnumerable<T>> GetAllAsync();
        Task<bool> DeleteAsync(Guid id);
        Task AddAsync(T entity);
        Task UpdateAsync(T entity);

        Task<IEnumerable<T>> GetAllWithDeletedAsync();
        Task<T?> GetByIdWithDeletedAsync(Guid id);
        Task<int> CountAsync(Expression<Func<T, bool>>? predicate = null);
        Task<decimal> SumAsync(Expression<Func<T, bool>> predicate, Expression<Func<T, decimal>> selector);
        Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate,
        params Expression<Func<T, object>>[] includes);
        Task<IEnumerable<T>> FindWithDeletedAsync(Expression<Func<T, bool>> predicate,
    params Expression<Func<T, object>>[] includes);

    }
}
