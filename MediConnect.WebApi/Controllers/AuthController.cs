using MediConnect.Application.DTOs.Request;
using MediConnect.Application.Interfaces;
using MediConnect.Domain.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MediConnect.WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        /// <summary>
        /// Đăng ký tài khoản mới
        /// </summary>
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequest request)
        {
            var message = await _authService.RegisterAsync(request);
            return Ok(new { Success = true, Message = message });
        }

        /// <summary>
        /// Đăng nhập lấy Token
        /// </summary>
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            // Gọi tầng Service để lấy token
            var token = await _authService.Login(request.Username, request.Password);

            return Ok(new
            {
                Success = true,
                Message = "Đăng nhập thành công",
                Token = token
            });
        }

        //<summary>
        /// Cấp Role cho người dùng (Chỉ Admin)
        ///</summary>
        [Authorize(Roles = AppRoles.Admin)]
        [HttpPost("assign_role")]
        public async Task<IActionResult> AssignRole([FromBody] AssignRoleRequest request)
        {
            await _authService.AssignRoleAndProfileAsync(request);
            return Ok(new { Success = true, Message = "Cấp quyền thành công!" });
        }


        //<summary>
        /// lấy danh sách User (Chỉ Admin)
        ///</summary>
        [Authorize(Roles = AppRoles.Admin)]
        [HttpGet("get_users_for_assignment")]
        public async Task<IActionResult> GetUsersForAssignment()
        {
            // Gọi Service lấy danh sách các user (có thể chỉ lấy ID, Email, FullName)
            // Code ví dụ, bạn gọi Service của bạn ở đây:
            var users = await _authService.GetAllUsersAsync();

            return Ok(new { Success = true, Data = users, Message = "lấy thành công!" });
        }
    }
}
