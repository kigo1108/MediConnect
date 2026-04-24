using MediConnect.Application.DTOs.Request;
using MediConnect.Application.Interfaces;
using MediConnect.Application.Services;
using MediConnect.Domain.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MediConnect.WebApi.Controllers
{
    /// <summary>
    /// Controller này sẽ dành cho ADMIN để quản lý các chức năng liên quan đến người dùng, vai trò, và thống kê tổng quan của hệ thống.
    /// </summary>
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class AdminController : ControllerBase
    {
        private readonly IAdminService _adminService;
        /// <summary>
        /// Khởi tạo AdminController với IAdminService được tiêm vào
        /// </summary>
        public AdminController(IAdminService adminService)
        {
            _adminService = adminService;
        }

        ///<summary>
        /// Lấy Bảng thống kê
        ///</summary>
        [Authorize(Roles = "Admin")]
        [HttpGet("dashboard-stats")]
        public async Task<IActionResult> GetDashboardStats()
        {
            var stats = await _adminService.GetDashboardStatsAsync();
            return Ok(new
            {
                Success = true,
                Message = "Lấy thống kê thành công",
                Data = stats
            });

        }

        ///<summary>
        /// Cấp Role cho người dùng (Chỉ Admin)
        ///</summary>
        [Authorize(Roles = AppRoles.Admin)]
        [HttpPost("assign_role")]
        public async Task<IActionResult> AssignRole([FromBody] AssignRoleRequest request)
        {
            await _adminService.AssignRoleAndProfileAsync(request);
            return Ok(new { Success = true, Message = "Cấp quyền thành công!" });
        }


        ///<summary>
        /// lấy danh sách User (Chỉ Admin)
        ///</summary>
        [Authorize(Roles = AppRoles.Admin)]
        [HttpGet("get_users_for_assignment")]
        public async Task<IActionResult> GetUsersForAssignment([FromQuery] string search = "")
        {
            var users = await _adminService.GetAllUsersAsync(search);
            return Ok(new { Success = true, Data = users, Message = "lấy thành công!" });
        }


        ///<summary>
        /// Xem thông tin của 1 bệnh nhân kèm số lần đã đặt lịch
        ///</summary>
        [Authorize(Roles =AppRoles.Admin)]
        [HttpGet("Get_All_Patients")]
        public async Task<IActionResult> GetAllPatients([FromQuery] string? search)
        {
            var data= await _adminService.GetPatientAsync(search);
            return Ok(new { Success = true, Data = data, });
        }

        ///<summary>
        /// Khóa tài khoản
        ///</summary>
        [Authorize(Roles =AppRoles.Admin)]
        [HttpPut("Toggle_Lock_Patient/{patientId}")]
        public async Task<IActionResult> ToggleLockPatient(Guid patientId)
        {
            await _adminService.TooglePatientLockAsync(patientId);
            return Ok(new { Success = true, Message = "Cập nhật trạng thái tài khoản thành công!" });
        }
    }
}
