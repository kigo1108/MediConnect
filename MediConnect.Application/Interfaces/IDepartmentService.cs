using MediConnect.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace MediConnect.Application.Interfaces
{
    public interface IDepartmentService
    {
        Task<List<DepartmentResponse>> GetAllDepartmentsAsync();
        Task<Guid> CreateDepartmentAsync(CreateDepartmentRequest request);  
    }
}
