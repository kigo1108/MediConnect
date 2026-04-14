using MediConnect.Application.DTOs.Request;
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
    }
}
