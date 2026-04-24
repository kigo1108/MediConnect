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


        /// <summary>
        /// Đồng ý cho thanh toán hóa đơn
        /// </summary>
        [HttpPost("confirm-payment/{id}")]
        [Authorize(Roles = AppRoles.Admin)] // Chỉ Admin/Lễ tân mới được xác nhận tiền
        public async Task<IActionResult> ConfirmPayment(Guid id)
        {
            var result = await _invoiceService.ConfirmPaymentAsync(id);
            return Ok(new { Success = result, Message = result ? "Đã thanh toán" : "Lỗi" });
        }
        /// <summary>
        /// cho Bệnh nhân nhấn "Thanh toán"
        /// </summary>
        [HttpPost("request-payment/{invoiceId}")]
        public async Task<IActionResult> RequestPayment(Guid invoiceId)
        {
            var result = await _invoiceService.RequestPaymentAsync(invoiceId);
            if (!result) return BadRequest(new { Success = false, Message = "Lỗi khi gửi yêu cầu." });

            return Ok(new { Success = true, Message = "Đã gửi yêu cầu thanh toán tới thu ngân!" });
        }

        /// <summary>
        /// cho Admin/Thu ngân xem danh sách chờ
        /// </summary>
        [HttpGet("pending-invoices")]
        [Authorize(Roles = AppRoles.Admin)] // Chỉ Admin mới được xem
        public async Task<IActionResult> GetPendingInvoices()
        {
            var data = await _invoiceService.GetPendingInvoicesAsync();
            return Ok(new { Success = true, Data = data });
        }
    }
}
