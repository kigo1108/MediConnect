using MediConnect.WebApi.Extensions;
using MediConnect.WebApi.Middlewares;

var builder = WebApplication.CreateBuilder(args);

// 1. Đăng ký Controllers
builder.Services.AddControllers();

// 2. Đăng ký các Layer (Não bộ & Tay chân)
builder.Services.AddApplicationServices();
builder.Services.AddInfrastructureServices(builder.Configuration);

// 3. Đăng ký Swagger & JWT (Từ các file Extensions của bạn)
builder.Services.AddSwaggerDocumentation();
builder.Services.AddJwtAuthentication(builder.Configuration);

// 4. Cấu hình CORS để cho phép Frontend (React) truy cập API
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReactApp", policy =>
    {
        policy.WithOrigins("http://localhost:5173") // Điền đúng địa chỉ Frontend của bạn
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

var app = builder.Build();

// ==========================================
// THIẾT LẬP ĐƯỜNG ỐNG REQUEST (MIDDLEWARES)
// ==========================================

// 1. Phễu bắt lỗi phải nằm cao nhất
app.UseMiddleware<ExceptionMiddleware>();

// 2. Bật giao diện Swagger test API
if (app.Environment.IsDevelopment())
{
    app.UseSwaggerDocumentation();
}

app.UseHttpsRedirection();
app.UseCors("AllowReactApp");

// 3. BẢO MẬT: Quét thẻ JWT -> Kiểm tra quyền (Bắt buộc theo thứ tự này)
app.UseAuthentication();
app.UseAuthorization();

// 4. Đích đến
app.MapControllers();

app.Run();