using MediConnect.Application.Interfaces;
using MediConnect.Infrastructure.Data;
using MediConnect.Infrastructure.Repositories;
using MediConnect.Infrastructure.Services.External;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace Microsoft.Extensions.DependencyInjection
{
    public static class InfrastructureServiceExtensions
    {
        public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration config)
        {
            // Cấu hình kết nối MariaDB bằng cách lấy chuỗi kết nối từ appsettings.json
            var connectionString = config.GetConnectionString("DefaultConnection");

            services.AddDbContext<ApplicationDbContext>(options =>
    options.UseMySql(
        connectionString,
        ServerVersion.AutoDetect(connectionString),
        b => b.MigrationsAssembly("MediConnect.Infrastructure") // <--- CHÍNH LÀ DÒNG CHỈ ĐIỂM NÀY NÈ!
    ));

            // Đăng ký GenericRepository dùng chung cho mọi Entity
            services.AddScoped(typeof(IGenericRepository<>),typeof(GenericRepository<>));
            // Đăng ký UnitOfWork
            services.AddScoped<IUnitOfWork, UnitOfWork>();
            // Dang ki Di cho UploadService
            services.AddScoped<IFileService, FileService>();


            return services;
        }
    }
}
