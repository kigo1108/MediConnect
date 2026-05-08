using MediConnect.Application.Interfaces;
using MediConnect.Domain.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace MediConnect.WebApi.Controllers
{

    /// <summary>
    /// Controller này sẽ quản lý các chức năng liên quan đến hóa đơn
    /// </summary>
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class InvoiceController : ControllerBase
    {
        private readonly IInvoiceService _invoiceService;

        /// <summary>
        /// Khởi tạo InvoiceController với IInvoiceService được tiêm vào
        /// </summary>
        public InvoiceController(IInvoiceService invoiceService)
        {
            _invoiceService = invoiceService;
        }

        /// <summary>
        /// Dùng để lấy xem hóa đơn của bệnh nhân đang đăng nhập
        /// </summary>

        [HttpGet("my-invoices")]
        public async Task<IActionResult> GetMyInvoices([FromQuery] bool onlyUnpaid = false)
        {
            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userIdString)) return Unauthorized();

            Guid userId = Guid.Parse(userIdString);
            var data = await _invoiceService.GetInvoicesByPatientAsync(userId, onlyUnpaid);
            return Ok(new { Success = true, Data = data });
        }


        // 1. Bệnh nhân bấm nút -> Gọi API này để lấy cái Link VNPay
        [HttpPost("create-payment-url/{invoiceId}")]
        [Authorize(Roles = "Patient")]
        public async Task<IActionResult> CreatePaymentUrl(Guid invoiceId)
        {
            var remoteIp = HttpContext.Connection.RemoteIpAddress?.ToString();
            var ipAddress = (string.IsNullOrEmpty(remoteIp) || remoteIp == "::1") ? "127.0.0.1" : remoteIp;

            var url = await _invoiceService.CreatePaymentUrlAsync(invoiceId, ipAddress);
            return Ok(new { paymentUrl = url });
        }

        // 2. Quẹt thẻ xong VNPay sẽ ném user về cái link này
        [HttpGet("vnpay-return")]
        [AllowAnonymous]
        public async Task<IActionResult> VnPayReturn([FromServices] IConfiguration config)
        {
            // Lấy toàn bộ tham số trên URL do VNPay nhét vào
            var queryDictionary = HttpContext.Request.Query;

            bool isSuccess = await _invoiceService.ProcessVnPayReturnAsync(queryDictionary);

            string frontendUrl = config["FrontendBaseUrl"] ?? "http://localhost:5173";
            frontendUrl = frontendUrl.TrimEnd('/');
            if (isSuccess)
            {
                return Redirect($"{frontendUrl}/payment-success");
            }

            return Redirect($"{frontendUrl}/payment-failed");
        }
    }
}
