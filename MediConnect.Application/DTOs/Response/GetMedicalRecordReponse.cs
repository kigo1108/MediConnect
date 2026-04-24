using System;
using System.Collections.Generic;
using System.Reflection.Emit;
using System.Text;
using static MediConnect.Application.DTOs.Request.CreateMedicalRecordRequest;

namespace MediConnect.Application.DTOs.Response
{
    public class GetMedicalRecordReponse
    {
        public string? DoctorName { get; set; }
        public string? PatientName { get; set; }
        public DateTime Date { get; set; }
        public string? Symptoms { get; set; }
        public string? Diagnosis { get; set; }
        public List<PrescriptionItemRequest> Medicines { get; set; } = new List<PrescriptionItemRequest>();
        public List<MedicalRecordAttachmentRequest> Attachments { get; set; } = new List<MedicalRecordAttachmentRequest>();
        public class PrescriptionItemRequest
        {
            public Guid MedicineId { get; set; } 
            public string? MedicineName { get; set; }
            public int Quantity { get; set; }
            public string? Instructions { get; set; } // Cách dùng
            public string? TotalPrice { get; set; } // Giá tiền của phần thuốc này (Đã tính Quantity * UnitPrice)
        }
        public class MedicalRecordAttachmentRequest
        {
            public string? FileUrl { get; set; }
            public string? Description { get; set; }
        }
    }
}
