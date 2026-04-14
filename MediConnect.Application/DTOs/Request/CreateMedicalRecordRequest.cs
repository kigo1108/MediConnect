using System;
using System.Collections.Generic;
using System.Text;

namespace MediConnect.Application.DTOs.Request
{
    public class CreateMedicalRecordRequest
    {
        public Guid AppointmentId { get; set; }
        public string? Symptoms { get; set; }
        public string? Diagnosis { get; set; }
        public string? Prescription{get; set;}
    }
}
