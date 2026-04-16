using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace MediConnect.Application.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        Task<int> SaveChangesAsync(); 
        Task BeginTransactionAsync(IsolationLevel isolationLevel  =IsolationLevel.ReadCommitted);
        Task CommitTransactionAsync();
        Task RollBackTransactionAsync();
    }
}
