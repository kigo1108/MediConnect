using MediConnect.Application.DTOs;
using MediConnect.Application.Services;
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
        public AppointmentController(IAppointmentService appointmentService) {
            _appointmentService = appointmentService;
        }

        ///<summary>
        ///Check in
        ///</summary>
        [HttpPost("{appointmentId}/check-in")]
        public async Task<IActionResult> Check_in(Guid appointmentId, [FromBody] CheckInRequest queueNumber)
        {

            await _appointmentService.CheckInPatientAsync(appointmentId, queueNumber.QueueNumber);
            return Ok(new
            {
                Success = true,
                Message = "Check-in thành công",
                QueueNumber = queueNumber.QueueNumber
            });
        }
        /// <summary>
        /// Đặt lịch khám mới
        /// </summary>
        [HttpPost("Create_Appointment")]
        public async Task<IActionResult> CreateAppointment([FromBody] CreateAppointmentRequest request)
        {
            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userIdString))
            {
                return Unauthorized(new { Message = "Token không hợp lệ hoặc đã hết hạn." });
            }

            Guid currentPatientId = Guid.Parse(userIdString);
            var newAppointmentId =await _appointmentService.CreareAppoimentAsync(currentPatientId, request);
            return Ok(new
            {
                Success = true,
                Message = "Đặt lịch khám thành công",
                Data = newAppointmentId
            });
        }
        // 4. DTO (Data Transfer Object) nhỏ gọn để hứng dữ liệu JSON từ Client gửi lên
        // Ví dụ Client gửi: { "queueNumber": 15 }
        public class CheckInRequest
        {
            public int QueueNumber { get; set; }
        }
    }
}
