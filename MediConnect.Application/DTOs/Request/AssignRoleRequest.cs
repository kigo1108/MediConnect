using System;
using System.Collections.Generic;
using System.Text;

namespace MediConnect.Application.DTOs.Request
{
    public class AssignRoleRequest
    {

        public Guid UserId { get; set; }

        public string NewRole { get; set; } = string.Empty; // "Doctor", "Admin", v.v.
        public DoctorProfileDto? DoctorProfile { get; set; } // Chỉ cần nếu NewRole là "Doctor"
    }
    public class DoctorProfileDto
    {
        public string DoctorCode { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Specialty { get; set; } = string.Empty;

        public Guid DepartmentId { get; set; }
    }
}
