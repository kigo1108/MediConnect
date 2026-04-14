using System;
using System.Collections.Generic;
using System.Reflection.Emit;
using System.Text;

namespace MediConnect.Application.DTOs.Request
{
    public class UpdateDoctorRequest
    {
        public Guid Id { get; set; }
        public string Specialty { get; set; }
        public Guid DepartmentId { get; set; }
    }
}
