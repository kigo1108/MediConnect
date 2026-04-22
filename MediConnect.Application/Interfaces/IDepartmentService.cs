using MediConnect.Application.DTOs.Request;
using MediConnect.Application.DTOs.Response;
using System;
using System.Collections.Generic;
using System.Text;

namespace MediConnect.Application.Interfaces
{
    public interface IDepartmentService
    {
        Task<List<DepartmentResponse>> GetAllDepartmentsAsync();
        Task<Guid> CreateDepartmentAsync(CreateDepartmentRequest request);
        Task<bool> UpdateDepartmentAsync(UpdateDepartmentRequest request);
        Task<bool> DeleteDepartmentAsync(Guid id);
        Task<bool> RestoreDepartmentAsync(Guid id);
    }
}
