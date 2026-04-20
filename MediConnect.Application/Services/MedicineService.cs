using MediConnect.Application.DTOs;
using MediConnect.Application.Interfaces;
using MediConnect.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace MediConnect.Application.Services
{
    public class MedicineService : IMedicineService
    {
        private readonly IGenericRepository<Medicine> _medicineRepository;
        private readonly IUnitOfWork _unitOfWork;
        public MedicineService(IGenericRepository<Medicine> medicineRepository, IUnitOfWork unitOfWork)
        {
            _medicineRepository = medicineRepository;
            _unitOfWork = unitOfWork;
        }
        public async Task<bool> CreateMedicine(CreateMedicineRequest request)
        {
            // 1. Await để lấy danh sách thuốc thỏa mãn điều kiện
            var medicines = await _medicineRepository.FindAsync(m =>
                m.Name.ToLower() == request.name.ToLower());

            // 2. Lấy thuốc đầu tiên từ danh sách (Nếu không có thì trả về null)
            var existingMedicine = medicines.FirstOrDefault();
            if (existingMedicine != null)
            {
                throw new InvalidOperationException("Đã tồn tại thuốc này trong hệ thống!");
            }
            var medicine = new Medicine(request.name, request.unitPrice, request.stockQuantity, request.unit);
            await _medicineRepository.AddAsync(medicine);
            await _unitOfWork.SaveChangesAsync();
            return true;
        }

        public async Task<List<MedicineResponse>> GetallMedicine()
        {
            var medicines =await _medicineRepository.GetAllAsync();
            if (medicines == null || !medicines.Any())
            {
                throw new KeyNotFoundException("Không tìm thấy thuốc nào trong hệ thống.");
            }
            return medicines.Select(m => new MedicineResponse
            {
                Id = m.Id,
                Name = m.Name,
                UnitPrice = m.UnitPrice,
                StockQuantity = m.StockQuantity,
                Unit = m.Unit,
                IsActive =m.IsActive
            }).ToList();
        }

        public async Task<bool> ToggleActiveMedicine(Guid id, bool status)
        {
            var medicine = await _medicineRepository.GetByIdAsync(id);
            if (medicine == null)
            {
                throw new KeyNotFoundException("Không tìm thấy thuốc với ID đã cho.");
            }
            medicine.ToggleActiveStatus(status);
            await _medicineRepository.UpdateAsync(medicine);
            await _unitOfWork.SaveChangesAsync();
            return true;

        }

        public async Task<MedicineResponse> UpdateMedicinePrice(UpdateMedicinePriceRequest request)
        {
            var medicine = await _medicineRepository.GetByIdAsync(request.MedicineID);
            if (medicine == null)
            {
                throw new KeyNotFoundException("Không tìm thấy thuốc với ID đã cho.");
            }
            if (!medicine.IsActive)
            {
                throw new InvalidOperationException($"Thuốc {medicine.Name} hiện đã bị ngừng sử dụng trong bệnh vi");
            }
            {
                medicine.UpdateUnitPrice(request.NewPrice);
                await _medicineRepository.UpdateAsync(medicine);
                await _unitOfWork.SaveChangesAsync();
                return new MedicineResponse
                {
                    Id = medicine.Id,
                    Name = medicine.Name,
                    UnitPrice = medicine.UnitPrice,
                    StockQuantity = medicine.StockQuantity,
                    Unit = medicine.Unit
                };

            }
        }

        public async Task<MedicineResponse> UpdateMedicineStock(UpdateMedicineStockRequest request)
        {
            var medicine = await _medicineRepository.GetByIdAsync(request.MedicineID);
            if (medicine == null)
            {
                throw new KeyNotFoundException("Không tìm thấy thuốc với ID đã cho.");
            }
            if (!medicine.IsActive)
            {
                throw new InvalidOperationException($"Thuốc {medicine.Name} hiện đã bị ngừng sử dụng trong bệnh vi");
            }
            medicine.UpdateStock(request.AddedQuantity);
            await _medicineRepository.UpdateAsync(medicine);
            await _unitOfWork.SaveChangesAsync();
            return new MedicineResponse
            {
                Id = medicine.Id,
                Name = medicine.Name,
                UnitPrice = medicine.UnitPrice,
                StockQuantity = medicine.StockQuantity,
                Unit = medicine.Unit
            };
        }
    }
}
