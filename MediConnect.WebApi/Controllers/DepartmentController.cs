using MediConnect.Application.DTOs;
using MediConnect.Application.Interfaces;
using MediConnect.Domain.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MediConnect.WebApi.Controllers
{
    public class DepartmentController : ControllerBase
    {
        private readonly IDepartmentService _departmentService;

        public DepartmentController(IDepartmentService departmentService)
        {
            _departmentService = departmentService;
        }

        /// <summary>
        /// Lấy danh sách toàn bộ Khoa (Ai cũng xem được để Đặt lịch)
        /// </summary>
        [HttpGet("Get_All_Department")]
        [AllowAnonymous]
        public async Task<IActionResult> GetAllDepartments()
        {
            var departments = await _departmentService.GetAllDepartmentsAsync();
            return Ok(new { Success = true, Data = departments });
        }
        /// <summary>
        /// Thêm Khoa mới (Chỉ Admin)
        /// </summary>
        [HttpPost("Create_Department")]
        [Authorize(Roles = AppRoles.Admin)]
        public async Task<IActionResult> CreateDepartment([FromBody] CreateDepartmentRequest request)
        {
            var departmentId = await _departmentService.CreateDepartmentAsync(request);
            return Ok(new { Success = true, Message = "Thêm Khoa thành công!", DepartmentId = departmentId });
        }
    }
}
