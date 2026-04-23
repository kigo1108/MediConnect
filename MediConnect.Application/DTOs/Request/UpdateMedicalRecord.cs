using MediConnect.Domain.Entities;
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

