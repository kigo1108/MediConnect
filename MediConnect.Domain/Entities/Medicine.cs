using System;
using System.Collections.Generic;
using System.Text;

namespace MediConnect.Domain.Entities
{
    public class Medicine
    {
        public Guid Id { get; private set; }
        public string Name { get; private set; }
        public decimal UnitPrice { get; private set; } // Đơn giá
        public int StockQuantity { get; private set; } // Số lượng tồn kho
        public string Unit { get; private set; } // Đơn vị tính (Viên, Vỉ, Hộp)

        private Medicine() { }

        public Medicine( string name, decimal unitPrice, int stockQuantity, string unit)
        {   
            Id = Guid.NewGuid();
            Name = name;
            UnitPrice = unitPrice;
            StockQuantity = stockQuantity;
            Unit = unit;
        }

        // Hàm để trừ kho khi Bác sĩ kê đơn
        public void DecreaseStock(int quantity)
        {
            if (StockQuantity < quantity)
                throw new InvalidOperationException($"Thuốc {Name} không đủ số lượng trong kho (Còn: {StockQuantity}).");

            StockQuantity -= quantity;
        }
    }
}

