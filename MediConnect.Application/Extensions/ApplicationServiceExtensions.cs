using Hangfire;
using Hangfire.MySql;   
using MediConnect.Application.Interfaces;
using MediConnect.Application.Mappings;
using MediConnect.Application.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace Microsoft.Extensions.DependencyInjection
{
    public static class ApplicationServiceExtensions
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services, IConfiguration configuration)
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
            // Dang ki Di cho EmailService
            services.AddScoped<IEmailService, EmailService>();


            services.AddAutoMapper(cfg =>
            {
                cfg.AddProfile<MappingProfile>();
            });


            // Cấu hình hangfire
            services.AddScoped<IAppointmentCleanupService , AppointmentCleanupService>();
            services.AddHangfire(config => config
            .SetDataCompatibilityLevel(CompatibilityLevel.Version_180)
            .UseSimpleAssemblyNameTypeSerializer()
            .UseRecommendedSerializerSettings()
            .UseStorage(new MySqlStorage(
                configuration.GetConnectionString("DefaultConnection"), // Chuỗi kết nối MariaDB của bạn
                new MySqlStorageOptions
                {
                    TransactionIsolationLevel = System.Transactions.IsolationLevel.ReadCommitted,
                    QueuePollInterval = TimeSpan.FromSeconds(15),
                    JobExpirationCheckInterval = TimeSpan.FromHours(1),
                    CountersAggregateInterval = TimeSpan.FromMinutes(5),
                    PrepareSchemaIfNecessary = true, // TỰ ĐỘNG TẠO BẢNG: Cực kỳ quan trọng!
                    DashboardJobListLimit = 50000,
                    TransactionTimeout = TimeSpan.FromMinutes(1),
                    TablesPrefix = "Hangfire" // Các bảng sinh ra trong DB sẽ có tiền tố Hangfire_ để không lẫn với bảng của bạn
                }
            )));

            services.AddHangfireServer();
            return services;
        }
    }
}