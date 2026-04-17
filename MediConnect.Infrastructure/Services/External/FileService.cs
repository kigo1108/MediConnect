using MediConnect.Application.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using System;
using System.Collections.Generic;
using System.Text;

namespace MediConnect.Infrastructure.Services.External
{
    public class FileService : IFileService
    {
        private readonly IWebHostEnvironment _env;

        public FileService(IWebHostEnvironment env)
        {
            _env = env;
        }

        public async Task<string> UploadFileAsync(IFormFile file, string folderName = "uploads")
        {
            if (file == null || file.Length == 0)
                throw new ArgumentException("Vui lòng chọn một file để upload.");

            // 2. Bảo mật: Chỉ cho phép upload Ảnh hoặc PDF (Chống file .exe chứa virus)
            var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".pdf" };
            var extension = Path.GetExtension(file.FileName).ToLower();

            if (!allowedExtensions.Contains(extension))
                throw new ArgumentException("Chỉ định dạng JPG, PNG hoặc PDF được cho phép!");

            // 3. Giới hạn dung lượng (Ví dụ: Tối đa 5MB)
            if (file.Length > 5 * 1024 * 1024)
                throw new ArgumentException("Dung lượng file không được vượt quá 5MB.");

            // 4. Đổi tên file để tránh trùng lặp (Ví dụ: "anh-the.jpg" -> "img_987asda8s7.jpg")
            string newFileName = $"file_{Guid.NewGuid()}{extension}";

            // 5. Đường dẫn vật lý trên Server
            //string webRootPath = _env.WebRootPath;
            //if (string.IsNullOrWhiteSpace(webRootPath))
            //{
            //    // Nếu WebRootPath bị Null, ta mượn ContentRootPath (Thư mục chứa toàn bộ Project - CHẮC CHẮN LUÔN CÓ)
            //    // Rồi ta tự tay ghép chữ "wwwroot" vào.
            //    webRootPath = Path.Combine(_env.ContentRootPath, "wwwroot");
            //}
            string uploadFolder = Path.Combine(_env.WebRootPath, folderName);
            if (!Directory.Exists(uploadFolder))
            {
                Directory.CreateDirectory(uploadFolder);
            }

            // 6. Copy file từ luồng mạng (Network stream) vào Ổ cứng (Hard drive)

            string exactPath = Path.Combine(uploadFolder, newFileName);
            using (var stream = new FileStream(exactPath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            // Chỉ trả về đường dẫn tương đối (Ví dụ: "uploads/file_123.jpg")
            return $"{folderName}/{newFileName}";
        }
    }
}
