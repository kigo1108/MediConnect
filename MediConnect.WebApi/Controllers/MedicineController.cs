using MediConnect.Application.DTOs;
using MediConnect.Application.Interfaces;
using MediConnect.Domain.Constants;
using MediConnect.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MediConnect.WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MedicineController : ControllerBase
    {
        private readonly IMedicineService _medicineService;
        public MedicineController(IMedicineService medicineService)
        {
            _medicineService = medicineService;
        }
        /// <summary>
        /// Lấy tất cả thuốc trong kho 
        /// </summary>
        [Authorize(Roles = AppRoles.Doctor + "," + AppRoles.Admin)]
        [HttpGet("Get_All_Medicine_In_Stock")]
        public async Task<IActionResult> GetAllMedicineInStock()
        {
            var medicines = await _medicineService.GetallMedicine();
            return Ok(new
            {
                Success = true,
                Message = "Lấy tất cả thuốc trong kho thành công",
                Data = medicines
            });
        }



        /// <summary>
        /// thêm thuốc vào kho 
        /// </summary>
        [HttpPost("Add_Medicine_To_Stock")]
        [Authorize(Roles = AppRoles.Admin + "," + AppRoles.Doctor)]
        public async Task<IActionResult> AddMedicineToStock([FromBody] CreateMedicineRequest request)
        {
            var result = await _medicineService.CreateMedicine(request);
            if (!result) throw new Exception("Thêm thuốc vào kho thất bại");
            return Ok(new
            {
                Success = true,
                Message = "Thêm thuốc vào kho thành công"
            });

        }
        /// <summary>
        /// Cập nhật giá của thuốc trong kho (Chỉ Admin)
        /// </summary>
        [Authorize(Roles = AppRoles.Admin + "," + AppRoles.Doctor)]
        [HttpPut("Update_Medicine_Price")]
        public async Task<IActionResult> UpdateMedicinePrice( UpdateMedicinePriceRequest request)
        {
            var result = await _medicineService.UpdateMedicinePrice(request);

            return Ok(new
            {
                Success = true,
                Message = "Cập nhật giá thuốc thành công",
                Data = result
            });
        }
        /// <summary>
        /// Cập nhật số lượng của thuốc trong kho (Chỉ Admin)
        /// </summary>
        [Authorize(Roles = AppRoles.Admin + "," + AppRoles.Doctor)]
        [HttpPut("Update_Medicine_Stock")]
        public async Task<IActionResult> UpdateMedicineStock([FromBody] UpdateMedicineStockRequest request)
        {
            var result = await _medicineService.UpdateMedicineStock(request);
            return Ok(new
            {
                Success = true,
                Message = "Cập nhật số lượng thuốc thành công",
                Data = result
            });
        }

        /// <summary>
        /// Cập nhật trạng thái của thuốc trong kho (Chỉ Admin)
        /// </summary>
        [Authorize(Roles = AppRoles.Admin + "," + AppRoles.Doctor)]
        [HttpPut("Update_Medicine_Status")]
        public async Task<IActionResult> UpdateMedicineStatus(Guid MedicineID, bool Status)
        {
            var result = await _medicineService.ToggleActiveMedicine(MedicineID, Status);
            return Ok(new
            {
                Success = true,
                Message = "Cập nhật trạng thái thuốc thành công",
                Data = result
            });
        }
    }
    }