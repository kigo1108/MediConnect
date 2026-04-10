using MediConnect.Application.DTOs;
using MediConnect.Application.Interfaces;
using MediConnect.Domain.Constants;
using MediConnect.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Query;

namespace MediConnect.WebApi.Controllers
{
    public class DoctorController : ControllerBase  
    {
        private readonly IDoctorService _doctorService;
        public DoctorController(IDoctorService doctorService)
        {
            _doctorService = doctorService;
        }

        ///<summary>
        ///xem danh sách tất cả bác sĩ
        ///</summary>
        
        [HttpGet("GetAllDoctors")]
        public async Task<IActionResult> GetAllDoctors()
        {
            var doctors= await _doctorService.GetAllDoctorsAsync();
            if (doctors == null) throw new ArgumentException("không có bác sĩ nào trong hệ thống");
            return Ok(new
            {
                Success = true,
                Message = "Đặt lịch khám thành công",
                Data = doctors
            });
        }
        [Authorize(Roles = AppRoles.Admin)]

        [HttpPost("Create_Doctor")]
        public async Task<IActionResult> CreateDoctor(CreateDoctorRequest request)
        {
            var doctorId= await _doctorService.CreateDoctorAsync(request);
            return Ok(new { Success = true, Message = "Thêm Bác sĩ thành công!", DoctorId = doctorId });
        }
    }
}
