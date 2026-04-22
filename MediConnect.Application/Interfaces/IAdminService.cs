using MediConnect.Application.DTOs.Response;
using System;
using System.Collections.Generic;
using System.Text;

namespace MediConnect.Application.Interfaces
{
    public interface IAdminService
    {
        Task<DashboardStatsResponse> GetDashboardStatsAsync();
    }
}
