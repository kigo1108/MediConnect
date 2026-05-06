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
            try
            {
                var message = await _authService.RegisterAsync(request);
                return Ok(new { Success = true, Message = message });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Success = false, Message = ex.Message });
            }
        }

        /// <summary>
        /// Đăng nhập lấy Token
        /// </summary>
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            try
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
            catch (UnauthorizedAccessException ex) when (ex.Message == "NOT_CONFIRMED")
            {
                // Báo cho Frontend biết là acc này chưa xác thực email
                return StatusCode(403, new { Success = false, IsNotConfirmed = true, Message = "Tài khoản chưa xác thực Email." });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Success = false, Message = ex.Message });
            }
        }

        /// <summary>
        /// Xác thực mã OTP
        /// </summary>
        [HttpPost("verify-otp")]
        public async Task<IActionResult> VerifyOtp([FromBody] VerifyOtpRequest request)
        {
            var isSuccess = await _authService.VerifyOtpAsync(request.Email, request.OtpCode);
            if (isSuccess)
            {
                return Ok(new { Success = true, Message = "Xác thực tài khoản thành công! Bạn có thể đăng nhập." });
            }
            return BadRequest(new { Success = false, Message = "Mã OTP không hợp lệ hoặc đã hết hạn (sau 5 phút)." });
        }
        }

        // Class phụ để hứng dữ liệu OTP từ Frontend
        public class VerifyOtpRequest
        {
            public string Email { get; set; } = string.Empty;
            public string OtpCode { get; set; } = string.Empty;
        }



    }

