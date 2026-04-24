using MediConnect.Application.DTOs.Request;
using MediConnect.Application.DTOs.Response;
using System;
using System.Collections.Generic;
using System.Text;

namespace MediConnect.Application.Interfaces
{
    public interface IAdminService
    {
        Task<DashboardStatsResponse> GetDashboardStatsAsync();
        Task<bool> AssignRoleAndProfileAsync(AssignRoleRequest request);
        Task<List<UserResponse>> GetAllUsersAsync(string searchTerm = "");
        Task<List<PatientAdminResponse>> GetPatientAsync(string? searchTerm);
        Task<bool> TooglePatientLockAsync(Guid patientId);
    }
}
