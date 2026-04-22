using MediConnect.Application.DTOs.Request;
using MediConnect.Application.DTOs.Response;
using System;
using System.Collections.Generic;
using System.Text;

namespace MediConnect.Application.Interfaces
{
    public interface IAuthService
    {
        Task<string> Login(string username, string password);
        Task<string> RegisterAsync(RegisterRequest request);
        Task<bool> AssignRoleAndProfileAsync(AssignRoleRequest request);
        Task<List<UserResponse>> GetAllUsersAsync(string searchTerm ="");
    }
}
