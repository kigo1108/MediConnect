using MediConnect.Application.Interfaces;
using MediConnect.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace MediConnect.Infrastructure.Repositories
{
    public class GenericRepository<T> : IGenericRepository<T> where T : class
    {
        private readonly ApplicationDbContext _appdbContext;
        protected readonly DbSet<T> _dbSet;
        public GenericRepository(ApplicationDbContext appdbContext)
        {
            _appdbContext = appdbContext;
            _dbSet = appdbContext.Set<T>();
        }
        public async Task AddAsync(T entity)
        {
            await _appdbContext.Set<T>().AddAsync(entity);
            //await _appdbContext.SaveChangesAsync();
        }

        public async Task DeleteAsync(Guid id)
        {
            var entity = await _appdbContext.Set<T>().FindAsync(id);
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

        public Task UpdateAsync(T entity)
        {
            _appdbContext.Set<T>().Update(entity);
            _appdbContext.SaveChanges();
            return Task.CompletedTask;
        }
        public async Task<IEnumerable<T>> FindAsync(
            Expression<Func<T, bool>> predicate,
            params Expression<Func<T, object>>[] includes)
        {
            // Bắt đầu với IQueryable
            IQueryable<T> query = _dbSet;

            // Chạy vòng lặp: Gắn từng cái Include (JOIN) vào câu SQL
            foreach (var include in includes)
            {
                query = query.Include(include);
            }

            // Cuối cùng mới nhét điều kiện lọc (WHERE) và kéo data lên
            return await query.Where(predicate).ToListAsync();
        }
    }
    }
