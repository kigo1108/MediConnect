using System;
using System.Collections.Generic;
using System.Text;

namespace MediConnect.Application.DTOs
{
    public class DoctorResponse
    {
        public Guid Id { get; set; }
        public string DoctorId { get; set; }
        public string FullName { get; set; } =string.Empty;
        public string specialName { get; set; } = string.Empty;
        public string DepartmentName { get; set; } = string.Empty;

    }
}
