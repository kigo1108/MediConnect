using MediConnect.Application.Interfaces;
using MediConnect.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Microsoft.Extensions.DependencyInjection
{
    public static class ApplicationServiceExtensions
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            // Đăng ký Service của tầng nghiệp vụ vào hệ thống
            services.AddScoped<IAppointmentService, AppointmentService>();

            // Sau này có PatientService, DoctorService thì cứ viết tiếp vào đây

            // Dang ki Di cho AuthService
            services.AddScoped<IAuthService, Authservice>();

            return services;
        }
    }
}