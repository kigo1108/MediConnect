using MediConnect.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MediConnect.WebApi.Controllers
{
    [Route("api/[controller]")] 
    [ApiController]
    [Authorize]
    public class UploadController : ControllerBase
    {
        private readonly IFileService _fileService;

        public UploadController(IFileService fileService)
        {
            _fileService = fileService;
        }

        [HttpPost("file")]
        public async Task<IActionResult> UploadFile(IFormFile file)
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
    }
}
