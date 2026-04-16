using System;
using System.Collections.Generic;
using System.Text;

namespace MediConnect.Domain.Entities
{
    public class PrescriptionDetail
    {
        public Guid Id { get; private set; }
        public Guid MedicalRecordId { get; private set; }
        public Guid MedicineId { get; private set; }

        public int Quantity { get; private set; }
        public string Instructions { get; private set; } // Cách dùng (VD: Sáng 1 viên, tối 1 viên)
        public decimal TotalPrice { get; private set; } // Thành tiền = Quantity * UnitPrice

        // Navigation Properties (Để EF Core tự map khóa ngoại)
        public virtual MedicalRecord MedicalRecord { get; private set; }
        public virtual Medicine Medicine { get; private set; }

        private PrescriptionDetail() { }

        public PrescriptionDetail(Guid medicalRecordId, Guid medicineId, int quantity, string instructions, decimal unitPrice)
        {
            Id = Guid.NewGuid();
            MedicalRecordId = medicalRecordId;
            MedicineId = medicineId;
            Quantity = quantity;
            Instructions = instructions;
            TotalPrice = quantity * unitPrice; // Tự động tính tiền
        }
    }
}
