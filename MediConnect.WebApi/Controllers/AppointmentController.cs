using MediConnect.Application.DTOs;
using MediConnect.Application.Interfaces;
using MediConnect.Domain.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Query.Internal;
using System.Security.Claims;

namespace MediConnect.WebApi.Controllers
{
    [Authorize]
    [ApiController]
    // 2. Tự động lấy chữ "Appointment" làm URL: /api/Appointment
    [Route("api/[controller]")]
    public class AppointmentController : ControllerBase
    {
        private IAppointmentService _appointmentService;
        public AppointmentController(IAppointmentService appointmentService)
        {
            _appointmentService = appointmentService;
        }
        ///<summary>
        ///lấy tất cả danh sách appointment
        ///</summary>
        [HttpGet("GetAllApointment")]
        public async Task<IActionResult> Getallappoinment()
        {
            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userIdString))
            {
                return Unauthorized(new { Message = "Token không hợp lệ hoặc đã hết hạn." });
            }
            Guid userId = Guid.Parse(userIdString);
            var allappointment = await _appointmentService.GetAllAppointment(userId);
            if (allappointment == null) throw new ArgumentException("bạn chưa đăng kí lịch khám");
            return Ok(new
            {
                Success = true,
                Message = "lấy lịch khám thành công",
                Data = allappointment
            });
        }

        ///<summary>
        ///Check in
        ///</summary>
        [HttpPost("{appointmentId}/check-in")]
        public async Task<IActionResult> Check_in(Guid appointmentId)
        {
            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userIdString))
            {
                return Unauthorized(new { Message = "Token không hợp lệ hoặc đã hết hạn." });
            }
            Guid currentPatientId = Guid.Parse(userIdString);
            int queueNumber = await _appointmentService.CheckInPatientAsync(appointmentId, currentPatientId);
            return Ok(new
            {
                Success = true,
                Message = "Check-in thành công",
                QueueNumber = queueNumber
            });
        }
        /// <summary>
        /// Đặt lịch khám mới
        /// </summary>
        [HttpPost("Create_Appointment")]
        [Authorize]
        public async Task<IActionResult> CreateAppointment([FromBody] CreateAppointmentRequest request)
        {
            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userIdString))
            {
                return Unauthorized(new { Message = "Token không hợp lệ hoặc đã hết hạn." });
            }

            Guid currentPatientId = Guid.Parse(userIdString);
            var newAppointmentId = await _appointmentService.CreareAppoimentAsync(currentPatientId, request);
            return Ok(new
            {
                Success = true,
                Message = "Đặt lịch khám thành công",
                Data = newAppointmentId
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
    }
}
