using MediConnect.Application.DTOs.Request;
using MediConnect.Application.Interfaces;
using MediConnect.Domain.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MediConnect.WebApi.Controllers
{
    /// <summary>
    /// Controller này sẽ quản lý các chức năng liên quan đến xác thực và đăng ký người dùng, bao gồm đăng ký tài khoản mới và đăng nhập để lấy token.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        /// <summary>
        /// Khởi tạo AuthController với IAuthService được tiêm vào
        /// </summary>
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


        
    }
}
