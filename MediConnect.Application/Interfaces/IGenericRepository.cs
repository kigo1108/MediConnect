using System;
using System.Collections.Generic;
using System.Text;

namespace MediConnect.Application.Interfaces
{
    public interface IGenericRepository<T> where T : class
    {
         Task<T?> GetByIdAsync(Guid id);
         Task<IEnumerable<T>> GetAllAsync();
         Task DeleteAsync(Guid id);
         Task AddAsync(T entity); 
         void UpdateAsync(T entity);

    }
}
