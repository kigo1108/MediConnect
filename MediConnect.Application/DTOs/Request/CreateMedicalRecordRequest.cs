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
        public List<PrescriptionItemRequest> Medicines { get; set; } = new List<PrescriptionItemRequest>();
        public List<MedicalRecordAttachmentRequest> Attachments { get; set; } = new List<MedicalRecordAttachmentRequest>();
        public class PrescriptionItemRequest
        {
            public Guid MedicineId { get; set; }
            public int Quantity { get; set; }
            public string Instructions { get; set; } // Cách dùng
        }
        public class MedicalRecordAttachmentRequest
        {
            public string? FileUrl { get; set; }
            public string? Description { get; set; }
        }
    }
}
