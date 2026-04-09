using Microsoft.OpenApi;


namespace Microsoft.Extensions.DependencyInjection
{
    public static class SwaggerServiceExtensions
    {
        // 1. Hàm đăng ký Dịch vụ (Add)
        public static IServiceCollection AddSwaggerDocumentation(this IServiceCollection services)
        {
            services.AddEndpointsApiExplorer();
            services.AddSwaggerGen(c =>
            {
                // Thêm thông tin dự án cho xịn xò
                c.SwaggerDoc("v1", new OpenApiInfo
                {
                    Title = "MediConnect API - HIS Mini System",
                    Version = "v1",
                    Description = "Hệ thống điều phối khám bệnh thời gian thực"
                });
            });

            return services;
        }

        // 2. Hàm cấu hình Middleware (Use)
        public static IApplicationBuilder UseSwaggerDocumentation(this IApplicationBuilder app)
        {
            app.UseSwagger();
            app.UseSwaggerUI(c =>
            {
                c.SwaggerEndpoint("/swagger/v1/swagger.json", "MediConnect API v1");
            });

            return app;
        }
    }
}