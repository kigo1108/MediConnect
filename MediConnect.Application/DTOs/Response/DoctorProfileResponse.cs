using System;
using System.Collections.Generic;
using System.Text;

namespace MediConnect.Application.DTOs.Response
{
    public class DoctorProfileResponse
    {
        public string FullName { get; set; } = string.Empty;
        public string Number { get; set; } = string.Empty;
        public string Biography { get; set; } = string.Empty;
        public string Avatar { get; set; } =string.Empty;
    }
}
