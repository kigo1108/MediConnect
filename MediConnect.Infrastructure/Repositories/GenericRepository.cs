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

        public async Task<bool> DeleteAsync(Guid id)
        {
            var entity = await _appdbContext.Set<T>().FindAsync(id);
            if (entity != null)
            {
                _appdbContext.Set<T>().Remove(entity);
                await _appdbContext.SaveChangesAsync();
                return true;
            }
            return false;
        }

        public async Task<T?> GetByIdAsync(Guid id)
        {
            return await _appdbContext.Set<T>().FindAsync(id);
        }

        public async Task<IEnumerable<T>> GetAllAsync()
        {
            return await _appdbContext.Set<T>().ToListAsync();
        }

        public async Task UpdateAsync(T entity)
        {
            _appdbContext.Set<T>().Update(entity);
            await _appdbContext.SaveChangesAsync();
        }
        public async Task<T?> GetByIdWithDeletedAsync(Guid id)
        {
            // Chúng ta không dùng FindAsync được vì FindAsync không hỗ trợ IgnoreQueryFilters
            // Phải dùng FirstOrDefaultAsync kèm Lambda
            return await _dbSet.IgnoreQueryFilters()
                               .FirstOrDefaultAsync(e => EF.Property<Guid>(e, "Id") == id);
        }
        public async Task<IEnumerable<T>> GetAllWithDeletedAsync()
        {
            // IgnoreQueryFilters sẽ vô hiệu hóa cái "lưới lọc" trong DbContext
            return await _dbSet.IgnoreQueryFilters().ToListAsync();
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

        public async Task<int> CountAsync(Expression<Func<T, bool>>? predicate = null)
        {
            if (predicate == null)
            {
                return await _appdbContext.Set<T>().CountAsync();
            }
            return await _appdbContext.Set<T>().CountAsync(predicate);
        }
        public async Task<decimal> SumAsync(Expression<Func<T, bool>> predicate, Expression<Func<T, decimal>> selector)
        {
            // Nếu không có bản ghi nào khớp, SumAsync của EF Core mặc định trả về 0
            return await _dbSet.Where(predicate).SumAsync(selector);
        }
        public async Task<IEnumerable<T>> FindWithDeletedAsync(
    Expression<Func<T, bool>> predicate,
    params Expression<Func<T, object>>[] includes)
        {
            // 🔴 CHÌA KHÓA: IgnoreQueryFilters giúp bỏ qua filter IsDeleted
            IQueryable<T> query = _dbSet.IgnoreQueryFilters();

            foreach (var include in includes)
            {
                query = query.Include(include);
            }

            return await query.Where(predicate).ToListAsync();
        }
    }
}
