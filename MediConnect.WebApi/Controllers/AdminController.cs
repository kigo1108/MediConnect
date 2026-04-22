using MediConnect.Application.DTOs.Request;
using MediConnect.Application.Interfaces;
using MediConnect.Application.Services;
using MediConnect.Domain.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MediConnect.WebApi.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class AdminController : ControllerBase
    {
        private readonly IAdminService _adminService;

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

        //<summary>
        /// Cấp Role cho người dùng (Chỉ Admin)
        ///</summary>
        [Authorize(Roles = AppRoles.Admin)]
        [HttpPost("assign_role")]
        public async Task<IActionResult> AssignRole([FromBody] AssignRoleRequest request)
        {
            await _adminService.AssignRoleAndProfileAsync(request);
            return Ok(new { Success = true, Message = "Cấp quyền thành công!" });
        }


        //<summary>
        /// lấy danh sách User (Chỉ Admin)
        ///</summary>
        [Authorize(Roles = AppRoles.Admin)]
        [HttpGet("get_users_for_assignment")]
        public async Task<IActionResult> GetUsersForAssignment([FromQuery] string search = "")
        {
            var users = await _adminService.GetAllUsersAsync(search);
            return Ok(new { Success = true, Data = users, Message = "lấy thành công!" });
        }

    }
}
