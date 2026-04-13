using MediConnect.Application.DTOs;
using MediConnect.Application.Interfaces;
using MediConnect.Application.Services;
using MediConnect.Domain.Constants;
using MediConnect.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Query;
using System.Security.Claims;

namespace MediConnect.WebApi.Controllers
{
    public class DoctorController : ControllerBase  
    {
        private readonly IDoctorService _doctorService;
        private readonly IAppointmentService _appointmentService;
        public DoctorController(IDoctorService doctorService, IAppointmentService appointmentService)
        {
            _doctorService = doctorService;
            _appointmentService = appointmentService;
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


        /// <summary>
        /// Dành cho Bác sĩ: Xem danh sách bệnh nhân đang chờ khám hôm nay
        /// </summary>
        [HttpGet("waiting-patients")]
        [Authorize(Roles = AppRoles.Doctor)]
        public async Task<IActionResult> GetWaitingPatients()
        {
            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userIdString))
            {
                return Unauthorized(new { Message = "Token không hợp lệ hoặc đã hết hạn." });
            }
            Guid doctorId = Guid.Parse(userIdString);
            var waitingPatients = await _appointmentService.GetWaitingPatientsForDoctorAsync(doctorId);
            return Ok(new
            {
                Success = true,
                Message = "Lấy danh sách bệnh nhân đang chờ khám thành công",
                Data = waitingPatients
            });
        }

        /// <summary>
        /// Dành cho Bác sĩ: Hoàn thành bệnh án sau khi khám xong, đồng thời khóa bệnh án để không thể sửa đổi
        /// </summary>
        [HttpPost("Complete_Medical_Record")]
        [Authorize(Roles = AppRoles.Doctor)]

        public async Task<IActionResult> CompleteMedicalRecord( CreateMedicalRecordRequest request)
        {
            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userIdString))
            {
                return Unauthorized(new { Message = "Token không hợp lệ hoặc đã hết hạn." });
            }
            Guid doctorId = Guid.Parse(userIdString);
            var medicalRecordResponse = await _doctorService.CompleteExaminationAsync(doctorId, request);
            return Ok(new
            {
                Success = true,
                Message = "Hoàn thành bệnh án thành công",
                Data = medicalRecordResponse
            });
        }
        //[Authorize(Roles = AppRoles.Admin)]

        //[HttpPost("Create_Doctor")]
        //public async Task<IActionResult> CreateDoctor(AssignRoleRequest request)
        //{
        //    var doctorId= await _doctorService.CreateDoctorAsync(request);
        //    return Ok(new { Success = true, Message = "Thêm Bác sĩ thành công!", DoctorId = doctorId });
        //}
    }
}
