using MediConnect.Application.DTOs.Request;
using MediConnect.Application.Interfaces;
using MediConnect.Domain.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MediConnect.WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ScheduleController : Controller
    {
        private readonly IScheduleService _scheduleService;
        public ScheduleController(IScheduleService scheduleService)
        {
            _scheduleService = scheduleService;
        }

        ///<summary>
        ///Xem lịch làm việc của một Bác sĩ trong một ngày cụ thể (Bệnh nhân dùng)
        ///</summary>
        [HttpGet("Get_Doctor_Schedule")]
        public async Task<IActionResult> GetDoctorSchedules(Guid doctorId, [FromQuery] DateTime date)
        {
            var schedules = await _scheduleService.GetDoctorSchedulesAsync(doctorId, date);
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