using System;
using System.Collections.Generic;
using System.Text;

namespace MediConnect.Application.DTOs.Response
{
    public class InvoiceResponse
    {
        public Guid Id { get; set; }
        public Guid MedicalRecordId { get; set; }
        public string PatientName { get; set; }
        public decimal ConsultationFee { get; set; } // 200k
        public decimal MedicineFee { get; set; }     // Tổng tiền thuốc
        public decimal SubclinicalFee { get; set; }  // Tiền ảnh/xét nghiệm
        public decimal TotalAmount => ConsultationFee + MedicineFee + SubclinicalFee;
        public string IsPaid { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
