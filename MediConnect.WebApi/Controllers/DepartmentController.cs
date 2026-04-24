using MediConnect.Application.DTOs.Request;
using MediConnect.Application.Interfaces;
using MediConnect.Domain.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MediConnect.WebApi.Controllers
{
    /// <summary>
    /// Controller này sẽ quản lý các chức năng liên quan đến Khoa trong hệ thống, bao gồm xem, thêm, chỉnh sửa, xóa và khôi phục Khoa.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class DepartmentController : ControllerBase
    {
        private readonly IDepartmentService _departmentService;

        /// <summary>
        /// Khởi tạo DepartmentController với IDepartmentService được tiêm vào
        /// </summary>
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

        /// <summary>
        /// Chỉnh sửa thông tin Khoa (Chỉ Admin)
        /// </summary>
        [HttpPut("Update_Department")]
        [Authorize(Roles = AppRoles.Admin)]
        public async Task<IActionResult> UpdateDepartment([FromBody] UpdateDepartmentRequest request)
        {
            var result = await _departmentService.UpdateDepartmentAsync(request);
            if (result)
            {
                return Ok(new { Success = true, Message = "Cập nhật Khoa thành công!" });
            }
            else
            {
                return BadRequest(new { Success = false, Message = "Cập nhật Khoa thất bại!" });
            }
        }


        /// <summary>
        /// Xóa Khoa (Soft Delete - Chỉ Admin)
        /// </summary>
        [HttpDelete("Delete_Department/{id}")]
        [Authorize(Roles = AppRoles.Admin)]
        public async Task<IActionResult> DeleteDepartment(Guid id)
        {
            var result = await _departmentService.DeleteDepartmentAsync(id);
            if (!result) throw new Exception("Xóa khoa thất bại");

            return Ok(new
            {
                Success = true,
                Message = "Đã xóa Khoa thành công khỏi hệ thống!"
            });
        }
        /// <summary>
        ///  Hồi phục Khoa đã xóa (Chỉ Admin)
        /// </summary>
        /// <returns></returns>
        [HttpPut("Restore_Department/{id}")]
        [Authorize(Roles = AppRoles.Admin)]
        public async Task<IActionResult> RestoreDepartment(Guid id)
        {
            var result = await _departmentService.RestoreDepartmentAsync(id);
            return Ok(new { Success = true, Message = "Khôi phục Khoa thành công!" });
        }
    }
}
