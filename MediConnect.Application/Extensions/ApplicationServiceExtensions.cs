using MediConnect.Application.Interfaces;
using MediConnect.Application.Services;
using Microsoft.Extensions.DependencyInjection;
using MediConnect.Application.Mappings;
using System.Reflection;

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
            // Dang ki Di cho DoctorService
            services.AddScoped<IDoctorService, DoctorService>();
            // Dang ki Di cho DepartmentService
            services.AddScoped<IDepartmentService, DepartmentService>();
            // Dang ki Di cho Schedule
            services.AddScoped<IScheduleService, ScheduleService>();
            // Dang ki Di cho PatientService
            services.AddScoped<IPatientService, PatientService>();
            // Dang ki Di cho MedicineService
            services.AddScoped<IMedicineService, MedicineService>();
            // dang ki Di cho InvoiceService
            services.AddScoped<IInvoiceService, InvoiceService>();
            // Dang ki Di cho AdminService
            services.AddScoped<IAdminService, AdminService>();
            // Dang ki Di cho NotificationService
            services.AddScoped<INotificationService, NotificationService>();

            services.AddAutoMapper(cfg =>
            {
                cfg.AddProfile<MappingProfile>();
            });
            return services;
        }
    }
}