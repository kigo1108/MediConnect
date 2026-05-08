using MediConnect.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MediConnect.WebApi.Controllers
{
    /// <summary>
    /// Controller này sẽ nhận file từ client (thường là hình ảnh, PDF, v.v.) và nhờ Service lưu file đó vào thư mục "uploads" trong wwwroot.
    /// </summary>
    [Route("api/[controller]")] 
    [ApiController]
    [Authorize]
    public class UploadController : ControllerBase
    {
        private readonly IFileService _fileService;

        ///<summary>
        /// Khởi tạo UploadController với IFileService được tiêm vào.
        /// </summary>
        public UploadController(IFileService fileService)
        {
            _fileService = fileService;
        }


        /// <summary>
        /// Tải File lên hệ thống.
        /// </summary>

        [HttpPost("file")]
        public async Task<IActionResult> UploadFile( IFormFile file)
        {
            // Nhờ Service lưu file, Service sẽ trả về: "uploads/file_123.jpg"
            var relativePath = await _fileService.UploadFileAsync(file, "uploads");

            // Lễ tân (Controller) chỉ lo việc ráp nốt cái Domain ảo (http://localhost:xxxx) vào là xong
            string fileUrl = $"{Request.Scheme}://{Request.Host}/{relativePath}";

            return Ok(new
            {
                Success = true,
                Message = "Tải file lên hệ thống thành công!",
                FileUrl = fileUrl
            });
        }

        [HttpGet("debug-files")]
        public IActionResult DebugFiles([FromServices] IWebHostEnvironment env)
        {
            // 1. Lấy thông tin đường dẫn thật trên Server
            var contentRoot = env.ContentRootPath;
            var webRoot = env.WebRootPath;

            var wwwrootFolder = Path.Combine(contentRoot, "wwwroot");
            var uploadsFolder = Path.Combine(wwwrootFolder, "uploads");

            // 2. Thu thập lời khai
            var report = new
            {
                MoiTruong = new
                {
                    WebRoot_HienTai = webRoot ?? "NULL (Bị rỗng)",
                    ContentRoot_HienTai = contentRoot
                },
                ThuMuc = new
                {
                    CoThuMuc_Wwwroot_Khong = Directory.Exists(wwwrootFolder),
                    CoThuMuc_Uploads_Khong = Directory.Exists(uploadsFolder)
                },
                DanhSachFile = Directory.Exists(uploadsFolder)
                    ? Directory.GetFiles(uploadsFolder).Select(f => Path.GetFileName(f)).ToList()
                    : new List<string>()
            };

            return Ok(report);
        }
    }
}
