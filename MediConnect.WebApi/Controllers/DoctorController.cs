using MediConnect.Application.DTOs.Request;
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

    /// <summary>
    /// Controller này sẽ quản lý các chức năng liên quan đến Bác sĩ trong hệ thống, bao gồm xem danh sách bác sĩ, cập nhật thông tin bác sĩ, và quản lý bệnh án.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class DoctorController : ControllerBase
    {
        private readonly IDoctorService _doctorService;
        private readonly IAppointmentService _appointmentService;

        /// <summary>
        /// Khởi tạo DoctorController với IDoctorService và IAppointmentService được tiêm vào
        /// </summary>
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
            var doctors = await _doctorService.GetAllDoctorsAsync();
            if (doctors == null) throw new ArgumentException("không có bác sĩ nào trong hệ thống");
            return Ok(new
            {
                Success = true,
                Message = "Đặt lịch khám thành công",
                Data = doctors
            });
        }
        ///<summary>
        ///Sửa thông tin bác sĩ
        ///</summary>

        [HttpPut("Update_Doctor")]
        [Authorize(Roles = AppRoles.Admin)]
        public async Task<IActionResult> UpdateDoctor(UpdateDoctorRequest request)
        {
            var result = await _doctorService.UpdateDoctorAsync(request);
            if (!result) throw new Exception("Cập nhật thông tin bác sĩ thất bại");
            return Ok(new
            {
                Success = true,
                Message = "Cập nhật thông tin bác sĩ thành công"
            });
        }
        /// <summary>
        /// Dành cho Bác sĩ: Xem danh sách bệnh nhân đang chờ khám hôm nay
        /// </summary>
        [HttpGet("waiting_patients")]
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
        /// Dành cho Bác sĩ: Tạo bệnh án sau khi khám xong
        /// </summary>
        [HttpPost("Create_Medical_Record")]
        [Authorize(Roles = AppRoles.Doctor)]

        public async Task<IActionResult> CompleteMedicalRecord(CreateMedicalRecordRequest request)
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
        /// <summary>
        /// Dành cho Bác sĩ: Khóa bệnh án sau khi đã hoàn thành để không bị sửa đổi nữa
        /// </summary>



        ///<summary>
        ///Cập nhật bệnh án
        ///</summary>
        [HttpPut("Update_Medical_Record")]
        [Authorize(Roles = AppRoles.Doctor)]
        public async Task<IActionResult> UpdateMedicalRecord(UpdateMedicalRecord request)
        {
            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userIdString))
            {
                return Unauthorized(new { Message = "Token không hợp lệ hoặc đã hết hạn." });
            }
            Guid doctorId = Guid.Parse(userIdString);
            var result = await _doctorService.UpdateMedicalRecordAsync(doctorId, request);
            if (!result) throw new Exception("Cập nhật bệnh án thất bại");
            return Ok(new
            {
                Success = true,
                Message = "Cập nhật bệnh án thành công"
            });
        }

        /// <summary>
        /// đánh dấu hoàn thành bệnh án để không bị sửa đổi nữa
        /// </summary>

        [HttpPut("Mark_comple_Medical_Record")]
        [Authorize(Roles = AppRoles.Doctor)]
        public async Task<IActionResult> MarkCompleteMedicalRecord(Guid medicalRecordId)
        {
            var result = await _doctorService.MarkMedicalRecordAsync(medicalRecordId);
            if (!result) throw new Exception("Khóa bệnh án thất bại");
            return Ok(new
            {
                Success = true,
                Message = "Khóa bệnh án thành công"
            });
        }

        /// <summary>
        /// bản tóm tắt lịch sử khám bệnh của bệnh nhân, bao gồm các lần khám gần đây, chẩn đoán chính, và các ghi chú quan trọng khác
        /// </summary> 
        [HttpGet("patient-history-summary/{patientId}")]
        [Authorize(Roles = AppRoles.Doctor)]
        public async Task<IActionResult> GetPatientHistorySummary(Guid patientId)
        {
            var summary = await _doctorService.GetPatientHistorySummaryAsync(patientId);
            return Ok(new { Success = true, Data = summary });
        }


        ///<summary>
        ///chi tiết bệnh án, bao gồm thông tin về triệu chứng, chẩn đoán, đơn thuốc, và các tài liệu đính kèm liên quan đến lần khám cụ thể đó
        ///</summary>
        [HttpGet("medical-record-detail/{recordId}")]
        [Authorize(Roles = AppRoles.Doctor)]
        public async Task<IActionResult> GetMedicalRecordDetail(Guid recordId)
        {
            // Sử dụng chung DTO trả về với Patient
            var detail = await _doctorService.GetMedicalRecordDetailForDoctorAsync(recordId);
            return Ok(new { Success = true, Data = detail });
        }

        /// <summary>
        /// Lấy danh sách bệnh án đang lưu nháp (chưa khóa) của bác sĩ
        /// </summary>
        [HttpGet("Get_Record")]
        [Authorize(Roles = AppRoles.Doctor)]
        public async Task<IActionResult> GetRecord(bool isDraft)
        {
            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userIdString)) return Unauthorized();

            Guid doctorId = Guid.Parse(userIdString);
            var data = await _doctorService.GetMedicalRecordsByStatusAsync(doctorId, isDraft);

            return Ok(new { Success = true, Data = data });
        }
        /// <summary>
        /// Cập nhật thông tin hồ sơ cá nhân của bác sĩ đang đăng nhập.
        /// </summary>
        [Authorize(Roles = "Doctor")]
        [HttpPut("Update_My_Profile")]
        public async Task<IActionResult> UpdateMyProfile([FromBody] UpdateDoctorProfileRequest request)
        {
            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userIdString)) return Unauthorized();

            Guid doctorId = Guid.Parse(userIdString);

            var data = await _doctorService.UpdateDoctorProfileAsync(doctorId, request);
            return Ok(new { Success = true, Data = data });
        }


        /// <summary>
        /// Lấy thông tin hồ sơ cá nhân của bác sĩ đang đăng nhập.
        /// </summary>
        [Authorize(Roles = "Doctor")]
        [HttpGet("Get_My_Profile")]
        public async Task<IActionResult> GetMyProfile()
        {
            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userIdString)) return Unauthorized();

            Guid doctorId = Guid.Parse(userIdString);

            var data = await _doctorService.GetMyProfileAsync(doctorId);
            return Ok(new { Success = true, Data = data });
        }
    }
}
