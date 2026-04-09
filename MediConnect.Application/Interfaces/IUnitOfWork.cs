using System;
using System.Collections.Generic;
using System.Text;

namespace MediConnect.Application.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        Task<int> SaveChangesAsync(); 
    }
}
