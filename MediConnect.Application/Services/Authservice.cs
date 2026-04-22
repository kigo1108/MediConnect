using MediConnect.Application.DTOs.Request;
using MediConnect.Application.DTOs.Response;
using MediConnect.Application.Interfaces;
using MediConnect.Domain.Constants;
using MediConnect.Domain.Entities;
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
        private readonly IGenericRepository<Doctor> _doctorRepository;
        private readonly IGenericRepository<Patient> _patientRepository;
        private readonly IGenericRepository<Department> _departmentRepository;
        private readonly IUnitOfWork _unitOfWork;

        // TIÊM DATABASE VÀO ĐÂY
        public Authservice(IConfiguration config, IGenericRepository<User> userRepository, IGenericRepository<Patient> patientRepository, IUnitOfWork unitOfWork, IGenericRepository<Doctor> doctorRepository, IGenericRepository<Department> departmentRepository)
        {
            _config = config;
            _userRepository = userRepository;
            _doctorRepository = doctorRepository;
            _patientRepository = patientRepository;
            _unitOfWork = unitOfWork;
            _departmentRepository = departmentRepository;
        }
        public async Task<string> Login(string username, string password)
        {
            var users = await _userRepository.FindAsync(t => t.UserName == username);
            var user = users.FirstOrDefault();
            if (user == null) throw new InvalidOperationException("Sai tài khoản hoặc mật khẩu.");

            //so sánh 2 mật khẩu
            bool isPasswordValid = BCrypt.Net.BCrypt.Verify(password, user.PasswordHash);



            if (!isPasswordValid)
            {
                throw new UnauthorizedAccessException("Sai tài khoản hoặc mật khẩu.");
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
            var newUser = new User(request.Username, request.FullName, passwordHash, AppRoles.Patient);
            // 4. tự động tạo 1 patient có chung id với user vừa tạo
            var newPatient = new Patient(newUser.Id, request.FullName);

            // 4. Lưu xuống DB
            await _userRepository.AddAsync(newUser);
            await _patientRepository.AddAsync(newPatient);
            await _unitOfWork.SaveChangesAsync();

            return "Đăng ký tài khoản thành công!";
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
        public async Task<bool> AssignRoleAndProfileAsync(AssignRoleRequest request)
        {
            var user = await _userRepository.GetByIdAsync(request.UserId);
            if (user == null) throw new KeyNotFoundException("Người dùng không tìm thấy!");

            // ✅ Validate trước khi thay đổi state
            if (request.NewRole == AppRoles.Doctor)
            {
                if (request.DoctorProfile == null)
                    throw new ArgumentException("Cần thông tin hồ sơ bác sĩ!");

                var existingDoctor = await _doctorRepository.GetByIdAsync(request.UserId);
                if (existingDoctor != null)
                    throw new InvalidOperationException("Đã có hồ sơ bác sĩ!");

                var department = await _departmentRepository.GetByIdAsync(request.DoctorProfile.DepartmentId);
                if (department == null)
                    throw new KeyNotFoundException("Khoa không tồn tại!");
            }

            // ✅ Chỉ thay đổi state sau khi tất cả validation pass
            user.AssignRole(request.NewRole);
            await _userRepository.UpdateAsync(user);

            if (request.NewRole == AppRoles.Doctor)
            {
                var newDoctor = new Doctor(request.UserId, user.FullName,
                    request.DoctorProfile.DoctorCode, request.DoctorProfile.Specialty,
                    request.DoctorProfile.DepartmentId);
                await _doctorRepository.AddAsync(newDoctor);
            }

            // ✅ Save once - Atomic
            await _unitOfWork.SaveChangesAsync();

            return true;
            //var user = await _userRepository.GetByIdAsync(request.UserId);
            //if (user == null) throw new KeyNotFoundException("Không tìm thấy người dùng trong hệ thống!");

            //user.AssignRole(request.NewRole);
            //await _userRepository.UpdateAsync(user);
            //if (request.NewRole == AppRoles.Doctor )
            //{
            //    if (request.DoctorProfile == null) throw new ArgumentException("Cần cung cấp thông tin hồ sơ bác sĩ khi gán role Doctor!");
            //    var existingDoctor = await _doctorRepository.GetByIdAsync(request.UserId);
            //    if (existingDoctor != null)
            //    {
            //        throw new InvalidOperationException("Tài khoản này đã có hồ sơ Bác sĩ từ trước!");
            //    }
            //    var newDoctor = new Doctor(request.UserId, request.DoctorProfile.FullName, request.DoctorProfile.DoctorCode, request.DoctorProfile.Specialty, request.DoctorProfile.DepartmentId);

            //    await _doctorRepository.AddAsync(newDoctor);
            //}
            //var result = await _unitOfWork.SaveChangesAsync();

            //return true;
        }


        public async Task<List<UserResponse>> GetAllUsersAsync(string searchTerm="")
        {
            var users = await _userRepository.FindAsync(u =>
               string.IsNullOrEmpty(searchTerm) ||
               u.FullName.Contains(searchTerm) ||
               u.UserName.Contains(searchTerm));
            return users.Select(u => new UserResponse
            {
                UserId = u.Id,
                FullName = u.FullName,
                UserName = u.UserName
            }).ToList();

        }
    }
}
