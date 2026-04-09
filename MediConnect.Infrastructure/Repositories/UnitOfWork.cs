using MediConnect.Application.Interfaces;
using MediConnect.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace MediConnect.Infrastructure.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDbContext _appDbContext;
        public UnitOfWork(ApplicationDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }
        public void Dispose()
        {
          _appDbContext.Dispose(); 
        }

        public async Task<int> SaveChangesAsync()
        {
            return await _appDbContext.SaveChangesAsync();
        }
    }
}
