using MediConnect.Application.DTOs.Request;
using MediConnect.Application.Interfaces;
using MediConnect.Domain.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace MediConnect.WebApi.Controllers
{
    /// <summary>
    ///  Controller này sẽ quản lý lịch làm việc của các bác sĩ
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]

    public class ScheduleController : Controller
    {
        private readonly IScheduleService _scheduleService;

        /// <summary>
        /// Khởi tạo ScheduleController với IScheduleService được tiêm vào.
        /// </summary>
        public ScheduleController(IScheduleService scheduleService)
        {
            _scheduleService = scheduleService;
        }

        /// <summary>
        /// 1. Dành cho BỆNH NHÂN: Xem lịch hoạt động của 1 bác sĩ cụ thể
        /// </summary>
        [HttpGet("Get_Doctor_Schedule")]
        public async Task<IActionResult> GetDoctorSchedules(Guid doctorId, [FromQuery] DateTime date)
        {
            // Luôn truyền false vì bệnh nhân không cần thấy ca đã hủy
            var schedules = await _scheduleService.GetDoctorSchedulesAsync(doctorId, date, includeCancelled: false);
            return Ok(new { Success = true, Data = schedules });
        }

        /// <summary>
        /// 2. Dành cho ADMIN: Quản lý toàn bộ lịch (kể cả ca đã hủy)
        /// </summary>
        [HttpGet("Admin_Get_Schedules")]
        [Authorize(Roles = AppRoles.Admin)]
        public async Task<IActionResult> AdminGetSchedules(Guid doctorId, [FromQuery] DateTime date)
        {
            // Truyền true để Admin theo dõi được lịch sử các ca đã hủy
            var schedules = await _scheduleService.GetDoctorSchedulesAsync(doctorId, date, includeCancelled: true);
            return Ok(new { Success = true, Data = schedules });
        }

        /// <summary>
        /// 3. Dành cho BÁC SĨ: Tự xem lịch trực của chính mình
        /// </summary>
        [HttpGet("My_Schedules")]
        [Authorize(Roles = AppRoles.Doctor)]
        public async Task<IActionResult> GetMySchedules([FromQuery] DateTime date)
        {
            // Tự lấy ID từ Token để đảm bảo tính an toàn (Bác sĩ không thể xem lịch người khác qua ID trên URL)
            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userIdString)) return Unauthorized();

            Guid myDoctorId = Guid.Parse(userIdString);

            // Bác sĩ thường cũng chỉ cần xem lịch hoạt động, hoặc bạn có thể để true tùy nhu cầu
            var schedules = await _scheduleService.GetDoctorSchedulesAsync(myDoctorId, date, includeCancelled: false);
            return Ok(new { Success = true, Data = schedules });
        }

        /// <summary>
        /// Phân ca làm việc cho Bác sĩ (Chỉ Admin)
        /// </summary>
        [HttpPost("Create_Schedule")]
        [Authorize(Roles = AppRoles.Admin)]
        public async Task<IActionResult> CreateSchedule([FromBody] CreateScheduleRequest request)
        {
            var scheduleId = await _scheduleService.CreateScheduleAsync(request);
            return Ok(new { Success = true, Message = "Tạo ca làm việc thành công!", ScheduleId = scheduleId });
        }


        ///<summary>
        ///Hủy ca trực của 1 bác sĩ (Chỉ Admin)
        ///</summary>

        [HttpDelete("Cancel_Schedule")]
        [Authorize(Roles = AppRoles.Admin)]
        public async Task<IActionResult> CancelSchedule(Guid scheduleId)
        {
            var result = await _scheduleService.CancelScheduleAsync(scheduleId);
            return Ok(new { Success = true, Message = "Hủy ca làm việc thành công!", ScheduleId = scheduleId });
        }

        ///<summary>
        ///Sửa ca trực của 1 bác sĩ (Chỉ Admin)
        ///</summary>

        [HttpPut("Update_Schedule")]
        [Authorize(Roles = AppRoles.Admin)]
        public async Task<IActionResult> UpdateSchedule(Guid scheduleId, UpdateScheduleRequest request)
        {
            var updatedSchedule = await _scheduleService.UpdateScheduleAsync(scheduleId, request);
            return Ok(new { Success = true, Message = "Cập nhật ca làm việc thành công!", Data = updatedSchedule });
        }


    }
}