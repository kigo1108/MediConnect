using Microsoft.OpenApi;


namespace Microsoft.Extensions.DependencyInjection
{
    /// <summary>
    /// đăng kí các dịch vụ và middleware liên quan đến Swagger/OpenAPI để tự động tạo tài liệu API và giao diện thử nghiệm.
    /// </summary>
    public static class SwaggerServiceExtensions
    {
        /// <summary>
        /// 1. Hàm đăng ký Dịch vụ (Add)
        /// </summary>
        public static IServiceCollection AddSwaggerDocumentation(this IServiceCollection services)
        {
            services.AddEndpointsApiExplorer();
            services.AddSwaggerGen(options =>
            {
                // Cấu hình XML comments
                var xmlFilename = $"{System.Reflection.Assembly.GetExecutingAssembly().GetName().Name}.xml";
                options.IncludeXmlComments(Path.Combine(AppContext.BaseDirectory, xmlFilename));

                // Cấu hình Security Definition cho JWT
                options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    Name = "Authorization",
                    Type = SecuritySchemeType.Http,
                    Scheme = "bearer",
                    BearerFormat = "JWT",
                    In = ParameterLocation.Header,
                    Description = "Nhập token JWT của bạn vào đây."
                });

                // Cấu hình Security Requirement (Cú pháp mới bắt buộc cho bản v10)
                options.AddSecurityRequirement(document => new OpenApiSecurityRequirement
                {
                    [new OpenApiSecuritySchemeReference("Bearer", document)] = []
                });

                options.CustomSchemaIds(type => type.FullName);
            });
            return services;
        }


        /// <summary>
        /// 2. Hàm đăng ký Middleware (Use)
        /// </summary>
        public static IApplicationBuilder UseSwaggerDocumentation(this IApplicationBuilder app)
        {
            app.UseSwagger();
            app.UseSwaggerUI(options =>
            {
                // Nếu bạn dùng hoàn toàn Swashbuckle, hãy trỏ đường dẫn này về cấu hình mặc định của nó
                options.SwaggerEndpoint("/swagger/v1/swagger.json", "api v1");
            });
            return app;
        }
    }
}