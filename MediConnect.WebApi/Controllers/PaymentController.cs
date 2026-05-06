using MediConnect.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MediConnect.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PaymentController : ControllerBase
    {
        private readonly IInvoiceService _invoiceService;

        public PaymentController(IInvoiceService invoiceService)
        {
            _invoiceService = invoiceService;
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
        public async Task<IActionResult> VnPayReturn()
        {
            // Lấy toàn bộ tham số trên URL do VNPay nhét vào
            var queryDictionary = HttpContext.Request.Query;

            bool isSuccess = await _invoiceService.ProcessVnPayReturnAsync(queryDictionary);

            if (isSuccess)
            {
                return Ok("Thanh toán thành công! Hóa đơn đã được cập nhật.");
            }

            return BadRequest("Thanh toán thất bại hoặc có lỗi xảy ra.");
        }
    }
}
