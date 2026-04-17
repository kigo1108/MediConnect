using MediConnect.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace MediConnect.Application.Interfaces
{
    public interface IMedicineService
    {
        Task<bool> CreateMedicine(CreateMedicineRequest request);
        Task<List<MedicineResponse>> GetallMedicine();
        Task<MedicineResponse> UpdateMedicinePrice(UpdateMedicinePriceRequest request);
        Task<MedicineResponse> UpdateMedicineStock(UpdateMedicineStockRequest request);
        Task<bool> ToggleActiveMedicine(Guid id,bool status);
    }
}
