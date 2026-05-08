using Hangfire;
using MediConnect.Application.Hubs;
using MediConnect.Application.Hubs;
using MediConnect.Application.Interfaces;
using MediConnect.WebApi.Extensions;
using MediConnect.WebApi.Middlewares;
using Microsoft.EntityFrameworkCore;
using Serilog;
using Serilog.Events;
using Microsoft.Extensions.FileProviders;
using System.IO;

Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Override("Microsoft", LogEventLevel.Information)
    .Enrich.FromLogContext()
    .WriteTo.Console()
    .CreateBootstrapLogger();

try
{
    Log.Information("Bắt đầu khởi động Mediconnect");

    var builder = WebApplication.CreateBuilder(args);
    builder.Services.AddCors(options =>
    {
        options.AddPolicy("AllowReactApp",
            policy =>
            {
                policy.AllowAnyOrigin() // Cổng của Vite
                      .AllowAnyHeader()
                      .AllowAnyMethod();
                      //.AllowCredentials();
            });
    });
    builder.Host.UseSerilog((context, services, configuration) => configuration
        .ReadFrom.Configuration(context.Configuration)
        .ReadFrom.Services(services)
        .Enrich.FromLogContext());

    // 1. Đăng ký Controllers
    builder.Services.AddControllers();

    // 2. Đăng ký các Layer (Não bộ & Tay chân)
    builder.Services.AddApplicationServices(builder.Configuration);
    builder.Services.AddInfrastructureServices(builder.Configuration);

    // 3. Đăng ký Swagger & JWT (Từ các file Extensions)
    builder.Services.AddSwaggerDocumentation();
    builder.Services.AddJwtAuthentication(builder.Configuration);

    // 4. Đăng ký SignalR
    builder.Services.AddSignalR();


    builder.Services.AddMemoryCache();

    var app = builder.Build();
    // ==========================================
    using (var scope = app.Services.CreateScope())
    {
        var services = scope.ServiceProvider;
        try
        {
            var context = services.GetRequiredService<MediConnect.Infrastructure.Data.ApplicationDbContext>();


            // 1. Kiểm tra những gì đã xây trên TiDB
            var applied = context.Database.GetAppliedMigrations().ToList();

            // 2. Kiểm tra những bản vẽ đang cầm trên tay (Pending)
            var pending = context.Database.GetPendingMigrations().ToList();

            if (pending.Any())
            {
                context.Database.Migrate(); // Lệnh kích hoạt
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.ToString());
        }
    }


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

    //app.UseHttpsRedirection();
    // Cho phép truy cập các file tĩnh (như ảnh upload)
    var wwwrootPath = Path.Combine(app.Environment.ContentRootPath, "wwwroot");

    // Đảm bảo thư mục luôn tồn tại trước khi cấu hình
    if (!Directory.Exists(wwwrootPath))
    {
        Directory.CreateDirectory(wwwrootPath);
    }

    // Lắp "mắt kính" (PhysicalFileProvider) chỉ thẳng vào thư mục wwwroot
    app.UseStaticFiles(new StaticFileOptions
    {
        FileProvider = new PhysicalFileProvider(wwwrootPath),
        RequestPath = ""
    });

    app.UseCors("AllowReactApp");
    // 3. BẢO MẬT: Quét thẻ JWT -> Kiểm tra quyền (Bắt buộc theo thứ tự này)
    app.UseAuthentication();
    app.UseAuthorization();

    app.MapHub<NotificationHub>("/NotificationHub");

    // 4. Đích đến
    app.MapControllers();

    // 5. Hangfire
    app.UseHangfireDashboard();
    RecurringJob.AddOrUpdate<IAppointmentCleanupService>(
    "daily-cleanup-appointments",
    service => service.CleanupPendingAppointmentsAsync(),
    "59 23 * * *", // Mã Cron: Phút 59, Giờ 23, Mỗi ngày
    new RecurringJobOptions
    {
        TimeZone = TimeZoneInfo.FindSystemTimeZoneById("Asia/Ho_Chi_Minh") // ép múi giờ việt nam!
    });

    app.Run();
}
catch (Exception ex)
{
    Console.WriteLine("CRASH: " + ex.ToString());
    Log.Fatal(ex, "Máy chủ API bị sập trong quá trình khởi động!");
}
finally
{
    Log.Information("Shutting down...");
    Log.CloseAndFlush();
}