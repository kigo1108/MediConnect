using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Net;
using System.Text.Json;
using System.Threading.Tasks;

namespace MediConnect.WebApi.Middlewares
{
    /// <summary>
    /// Đăng kí khởi tạo Middleware để bắt các lỗi được hệ thống trả về
    /// </summary>
    public class ExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionMiddleware> _logger;

        // RequestDelegate chính là hàm tiếp theo trong đường ống. 
        /// <summary>
        /// Khởi tạo ExceptionMiddleware với RequestDelegate và ILogger được tiêm vào
        /// </summary>
        public ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        /// <summary>
        /// 
        /// </summary>
        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                // Cho phép Request đi tiếp vào Controller và các Service
                await _next(context);
            }
            catch (Exception ex)
            {
                // Nếu có bất kỳ lỗi nào ném ra, nó sẽ bị tóm tại đây!
                _logger.LogError(ex, ex.Message); // Vẫn in màu đỏ ra màn hình console cho Dev đọc
                await HandleExceptionAsync(context, ex); // Bọc lỗi lại cho Client
            }
        }

        private static Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            // Báo cho Client biết ta sẽ trả về JSON
            context.Response.ContentType = "application/json";

            // Phân loại lỗi để gán HTTP Status Code cho chuẩn mực
            context.Response.StatusCode = exception switch
            {
                KeyNotFoundException => (int)HttpStatusCode.NotFound,           // Lỗi 404: Không tìm thấy
                ArgumentException => (int)HttpStatusCode.BadRequest,            // Lỗi 400: Đầu vào sai
                InvalidOperationException => (int)HttpStatusCode.BadRequest,    // Lỗi 400: Sai quy tắc nghiệp vụ
                _ => (int)HttpStatusCode.InternalServerError                    // Lỗi 500: Lỗi hệ thống không lường trước
            };

            // Đóng gói Response
            var response = new
            {
                success = false,
                statusCode = context.Response.StatusCode,
                message = exception.Message,
                // Chỉ hiện chi tiết lỗi nếu là lỗi hệ thống (để giấu code thật)
                detail = context.Response.StatusCode == 500 ? "Lỗi hệ thống máy chủ." : null
            };

            var jsonResponse = JsonSerializer.Serialize(response);
            return context.Response.WriteAsync(jsonResponse);
        }
    }
}