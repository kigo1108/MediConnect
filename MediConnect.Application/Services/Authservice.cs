using MediConnect.Application.DTOs.Request;
using MediConnect.Application.DTOs.Response;
using MediConnect.Application.Interfaces;
using MediConnect.Domain.Constants;
using MediConnect.Domain.Entities;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;


namespace MediConnect.Application.Services
{
    public class Authservice : IAuthService
    {
        private readonly IConfiguration _config;
        private readonly IGenericRepository<User> _userRepository;
        private readonly IGenericRepository<Patient> _patientRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IEmailService _emailService;
        private readonly IMemoryCache _cache;

        // TIÊM DATABASE VÀO ĐÂY
        public Authservice(IConfiguration config, IGenericRepository<User> userRepository, IGenericRepository<Patient> patientRepository, IUnitOfWork unitOfWork, IGenericRepository<Doctor> doctorRepository,
            IGenericRepository<Department> departmentRepository, IEmailService emailService, IMemoryCache cache)
        {
            _config = config;
            _userRepository = userRepository;
            _patientRepository = patientRepository;
            _unitOfWork = unitOfWork;
            _emailService = emailService;
            _cache = cache;
        }
        public async Task<string> Login(string username, string password)
        {
            var users = await _userRepository.FindAsync(t => t.UserName == username);
            var user = users.FirstOrDefault();
            if (user == null) throw new InvalidOperationException("Sai tài khoản hoặc mật khẩu.");
            if (user.IsLocked == true) throw new InvalidOperationException("Tài khoản này đã bị ban");

            // So sánh 2 mật khẩu
            bool isPasswordValid = BCrypt.Net.BCrypt.Verify(password, user.PasswordHash);

            if (!isPasswordValid)
            {
                throw new UnauthorizedAccessException("Sai tài khoản hoặc mật khẩu.");
            }

            // CHẶN LOGIN NẾU CHƯA XÁC THỰC EMAIL
            if (!user.IsEmailConfirmed)
            {
                throw new UnauthorizedAccessException("NOT_CONFIRMED");
            }

            return GenerateJwtToken(user.Id, user.UserName, user.Roles);
        }

        public async Task<string> RegisterAsync(RegisterRequest request)
        {
            var existingUser = await _userRepository.FindAsync(t => t.UserName == request.Username);
            if (existingUser.Any()) throw new InvalidOperationException("Tên đăng nhập này đã có người sử dụng!");

            // 2. Băm mật khẩu (Hash Password) bằng BCrypt
            string passwordHash = BCrypt.Net.BCrypt.HashPassword(request.Password);
            // 3. Tạo Entity User mới với role mặc định là User
            var newUser = new User(request.Username, request.FullName, passwordHash, AppRoles.Patient, request.Email);
            // 4. tự động tạo 1 patient có chung id với user vừa tạo
            var newPatient = new Patient(newUser.Id, request.FullName);

            // 4. Lưu xuống DB
            await _userRepository.AddAsync(newUser);
            await _patientRepository.AddAsync(newPatient);
            await _unitOfWork.SaveChangesAsync();

            // Gửi otp
            string otpCode = new Random().Next(100000, 999999).ToString();
            _cache.Set($"OTP_{request.Email}", otpCode, TimeSpan.FromMinutes(5));

            string emailBody = $@"
                <h3>Chào mừng {request.FullName} đến với MediConnect!</h3>
                <p>Mã xác thực tài khoản của bạn là: <b style='color:red; font-size:20px;'>{otpCode}</b></p>
                <p>Mã này có hiệu lực trong vòng 5 phút. Vui lòng không chia sẻ cho bất kỳ ai.</p>";

            await _emailService.SendEmailAsync(request.Email, "Mã xác nhận đăng ký MediConnect", emailBody);

            return "Đăng ký thành công! Vui lòng kiểm tra email để nhập mã xác thực.";

        }

        private string GenerateJwtToken(Guid Id, string username, string role)
        {
            var jwtSettings = _config.GetSection("JwtSettings");
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings["SecretKey"]));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);


            //gói thông tin người dùng
            var Claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, Id.ToString()),
                new Claim (ClaimTypes.Name, username),
                new Claim(ClaimTypes.Role, role),
                new Claim(JwtRegisteredClaimNames.Jti , Guid.NewGuid().ToString())
            };


            //lập bản thiết kế cho token
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(Claims),
                Expires = DateTime.UtcNow.AddMinutes(double.Parse(jwtSettings["ExpiryMinutes"])),
                Issuer = jwtSettings["Issuer"],
                Audience = jwtSettings["Audience"],
                SigningCredentials = creds
            };
            var tokenHandler = new JwtSecurityTokenHandler();
            var token = tokenHandler.CreateToken(tokenDescriptor);

            return tokenHandler.WriteToken(token);

        }

        public async Task<bool> VerifyOtpAsync(string email, string otp)
        {
            if (_cache.TryGetValue($"OTP_{email}", out string savedOtp))
            {
                if (savedOtp == otp)
                {
                    var users = await _userRepository.FindAsync(u => u.Email == email);
                    var user = users.FirstOrDefault();

                    if (user != null)
                    {
                        user.ConfirmEmail(); // Gọi hàm xác nhận trong entity
                        await _unitOfWork.SaveChangesAsync();
                        _cache.Remove($"OTP_{email}"); // Xóa RAM
                        return true;
                    }
                }
            }
            return false;
        }

    }
}
