using System;
using System.Collections.Generic;
using System.Reflection.Emit;
using System.Text;

namespace MediConnect.Domain.Entities
{
    public class Invoice
    {
        public Guid Id { get; private set; }
        public Guid MedicalRecordId { get; private set; }
        public Decimal ConsultationFee { get; private set; }
        public Decimal MedicineFee { get; private set; }
        public Decimal SubclinicalFee { get; private set; }
        public Decimal TotalAmount { get; private set; }
        public DateTime InvoiceDate { get; private set; }
        public string PaymentStatus { get; private set; } = "Unpaid"; // Ví dụ: "Unpaid", "Paid", "Refunded"
        public virtual MedicalRecord MedicalrRecord { get; private set; }

        public Invoice(Guid medicalRecordId, Decimal consultationFee, Decimal medicineFee, Decimal subclinicalFee)
        {
            Id = Guid.NewGuid();
            MedicalRecordId = medicalRecordId;
            ConsultationFee = consultationFee;
            MedicineFee = medicineFee;
            SubclinicalFee = subclinicalFee;
            InvoiceDate = DateTime.Now;
            TotalAmount = consultationFee + medicineFee + subclinicalFee; // Tính tổng tiền
        }


        public void MarkAsPaid()
        {
            PaymentStatus = "Paid";
        }
        public void SetPending()
        {
            if (PaymentStatus == "Paid") throw new Exception("Hóa đơn đã thanh toán, không thể yêu cầu lại.");
            PaymentStatus = "Pending";
        }

        public void UpdateTotalAmout(Decimal consultationFee, Decimal medicineFee, Decimal subclinicalFee)
        {
            TotalAmount= consultationFee+ medicineFee + subclinicalFee;
            InvoiceDate = DateTime.Now; // Cập nhật lại ngày hóa đơn khi có thay đổi về phí
        }
    }
}
