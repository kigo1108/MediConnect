using System;
using System.Collections.Generic;
using System.Text;

namespace MediConnect.Application.DTOs.Response
{
    public class DoctorResponse
    {
        public Guid Id { get; set; }
        public string DoctorId { get; set; } =string.Empty;
        public string FullName { get; set; } =string.Empty;
        public string specialName { get; set; } = string.Empty;
        public string DepartmentName { get; set; } = string.Empty;

    }
}
