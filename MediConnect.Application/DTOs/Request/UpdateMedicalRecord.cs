using System;
using System.Collections.Generic;
using System.Text;

namespace MediConnect.Application.DTOs.Request
{
    public class UpdateMedicalRecord
    {
        public Guid Id { get; set; }
        public string? Diagnosis { get; set; }
        public string? Prescription { get; set; }
    }
}
