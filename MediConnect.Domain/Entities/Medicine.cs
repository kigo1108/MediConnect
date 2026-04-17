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
        public bool IsActive { get; private set; } = true;

        private Medicine() { }

        public Medicine(string name, decimal unitPrice, int stockQuantity, string unit)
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

        // Hàm cập nhật giá thuốc
        public void UpdateUnitPrice(decimal newPrice)
        {
            if (newPrice < 0)
                throw new ArgumentException("Đơn giá không được âm.");
            UnitPrice = newPrice;
        }

        // Hàm cập nhật số lượng tồn kho (Dùng khi nhập thuốc mới)
        public void UpdateStock(int quantity)
        {
            if (quantity < 0)
                throw new ArgumentException("Số lượng không được âm.");
            StockQuantity += quantity;
        }

        // Hàm khóa, mở thuốc
        public void ToggleActiveStatus(bool status)
        {
            IsActive = status;
        }

    }
}

