using System;
using System.Collections.Generic;
using System.Diagnostics.Contracts;
using System.Text;

namespace MediConnect.Application.DTOs.Response
{
    public class DepartmentResponse
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public bool IsDeleted { get; set; }
    }
}
