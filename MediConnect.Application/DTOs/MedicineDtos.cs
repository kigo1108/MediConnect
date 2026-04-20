using System;
using System.Collections.Generic;
using System.Text;

namespace MediConnect.Application.DTOs
{
    public class CreateMedicineRequest
    {
        public string name { set; get; }
        public decimal unitPrice { set; get; }
        public int stockQuantity { set; get; }
        public string unit { set; get; }

    }

    public class MedicineResponse
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public decimal UnitPrice { get; set; } // Đơn giá
        public int StockQuantity { get; set; } // Số lượng tồn kho
        public string Unit { get; set; } // Đơn vị tính (Viên, Vỉ, Hộp)
        public bool IsActive { get; set; }
    }

    public class UpdateMedicinePriceRequest
    {
        public Guid MedicineID { set; get; }
        public Decimal NewPrice { set; get; }
    }

    public class UpdateMedicineStockRequest
    {
        public Guid MedicineID { set; get; }
        public int AddedQuantity { set; get; }
    }
}
