using System;
using System.Collections.Generic;
using System.Text;

namespace MediConnect.Application.DTOs.Response
{
    public class MedicalHistoryResponse
    {
        public Guid AppointmentId { get; set; }
        public DateTime AppointmentDate { get; set; }
        public Guid MedicalRecordId { get; set; }
        public string? DepartmentName { get; set; }
        public string? DoctorName { get; set; }
        public string? Symptoms { get; set; }
        public string? Diagnosis { get; set; }
        public string? Prescription { get; set; }
    }
}
