using System;
using System.Collections.Generic;
using System.Text;

namespace MediConnect.Application.DTOs
{
    public class CreateDoctorRequest
    {
        public string DoctorId { get; set; } =string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Specialty { get; set; } = string.Empty;

        public Guid DepartmentId { get; set; }
    }
}
