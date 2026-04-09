using MediConnect.Application.Interfaces;
using MediConnect.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace MediConnect.Infrastructure.Repositories
{
    public class GenericRepository<T> : IGenericRepository<T> where T : class
    {
        private readonly ApplicationDbContext _appdbContext;
        public GenericRepository(ApplicationDbContext appdbContext)
        {
            _appdbContext = appdbContext;
        }
        public async Task AddAsync(T entity)
        {
            await _appdbContext.Set<T>().AddAsync(entity);
            await _appdbContext.SaveChangesAsync();
        }

        public async Task DeleteAsync(Guid id)
        {
            var entity = await  _appdbContext.Set<T>().FindAsync(id);
            if (entity != null)
            {
                _appdbContext.Set<T>().Remove(entity);
                await _appdbContext.SaveChangesAsync();
            }
            throw new Exception($"Xóa không thành công do ID{id} không tồn tại");
        }

        public async Task<T?> GetByIdAsync(Guid id)
        {
            return await _appdbContext.Set<T>().FindAsync(id);
        }

        public async Task<IEnumerable<T>> GetAllAsync()
        {
            return await _appdbContext.Set<T>().ToListAsync();
        }

        public void UpdateAsync(T entity)
        {
            _appdbContext.Set<T>().Update(entity);
            _appdbContext.SaveChanges();
        }
    }
}
