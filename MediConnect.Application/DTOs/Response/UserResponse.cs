using System;
using System.Collections.Generic;
using System.Text;

namespace MediConnect.Application.DTOs.Response
{
    public class UserResponse
    {
        public Guid UserId { get; set; }
        public string UserName { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string UserEmail { get; set; } = string.Empty;
    }
}
