using MediConnect.Application.DTOs.Request;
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
            if (!allappointment.Any()) throw new ArgumentException("bạn chưa đăng kí lịch khám");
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
            var newAppointmentId = await _appointmentService.CreateAppoimentAsync(currentPatientId, request);
            return Ok(new
            {
                Success = true,
                Message = "Đặt lịch khám thành công",
                Data = newAppointmentId
            });


        }


        ///<summary>
        /// Lấy Lịch sử khám của bệnh nhân
        ///</summary>
        [HttpGet("Get_History")]
        public async Task<IActionResult> GetHistory()
        {
            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userIdString))
            {
                return Unauthorized(new { Message = "Token không hợp lệ hoặc đã hết hạn." });
            }
            Guid currentPatientId = Guid.Parse(userIdString);
            var history = await _appointmentService.GetPatientMedicalHistoryAsync(currentPatientId);
            //if (!history.Any()) throw new ArgumentException("bạn chưa có lịch sử khám nào trong hệ thống");
            return Ok(new
            {
                Success = true,
                Message = "Lấy lịch sử khám thành công",
                Data = history
            });

        }

        /// <summary>
        /// Đổi ngày giờ khám (Chỉ Bệnh nhân)
        /// </summary>
        [HttpPut("Reschedule")]
        public async Task<IActionResult> RescheduleAppointment([FromBody] RescheduleRequest request)
        {
            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userIdString)) return Unauthorized();

            Guid currentPatientId = Guid.Parse(userIdString);
            var result = await _appointmentService.RescheduleAppointmentAsync(currentPatientId, request);

            return Ok(new
            {
                Success = true,
                Message = "Đổi lịch khám thành công!"
            });
        }

        /// <summary>
        /// hàm lấy thông tin 1 appointment cụ thể
        /// </summary>
        [HttpGet("GetById/{id}")]
        public async Task<IActionResult> GetAppointmentById(Guid id)
        {
            var data = await _appointmentService.GetAppointmentByIdAsync(id);
            return Ok(new { Success = true, Data = data });
        }

        /// <summary>
        /// Hủy lịch hẹn
        /// </summary>
        [HttpPut("Cancel/{appointmentId}")]
        public async Task<IActionResult> CancelAppointment(Guid appointmentId)
        {
            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userIdString)) return Unauthorized();

            Guid currentPatientId = Guid.Parse(userIdString);
            await _appointmentService.CancelAppointmentAsync(currentPatientId, appointmentId);

            return Ok(new
            {
                Success = true,
                Message = "Đã hủy lịch khám thành công!"
            });
        }
    }
}
