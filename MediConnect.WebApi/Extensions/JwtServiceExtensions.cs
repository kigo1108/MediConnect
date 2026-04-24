using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;

namespace MediConnect.WebApi.Extensions
{
    /// <summary>
    ///  Đăng kí các dịch vụ dùng để tạo jwt
    /// </summary>
    public static class JwtServiceExtensions
    {
        /// <summary>
        /// Khởi tạo JwtServiceExtensions với IServiceCollection và IConfiguration
        /// </summary>
        public static IServiceCollection AddJwtAuthentication(this IServiceCollection services, IConfiguration configuration)
        {
            var jwtSettings = configuration.GetSection("JwtSettings");
            var secretKey = jwtSettings["SecretKey"];
            services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            }).AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true, // Bắt buộc phải có chữ ký hợp lệ
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey)),

                    ValidateIssuer = true, // Kiểm tra người phát hành (Issuer)
                    ValidIssuer = jwtSettings["Issuer"],

                    ValidateAudience = true, // Kiểm tra đối tượng sử dụng (Audience)
                    ValidAudience = jwtSettings["Audience"],

                    ValidateLifetime = true, // Kiểm tra thời hạn (Hết hạn là đuổi ra)
                    ClockSkew = TimeSpan.Zero // [KIẾN THỨC] Mặc định .NET du di thêm 5 phút sau khi hết hạn, ta set về 0 để hết hạn là block ngay lập tức.
                };
            });
            // Bật tính năng phân quyền
            services.AddAuthorization();

            return services;
        }
    }
}
