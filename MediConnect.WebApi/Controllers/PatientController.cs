using MediConnect.Application.DTOs.Request;
using MediConnect.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace MediConnect.WebApi.Controllers
{
    /// <summary>
    /// Controller này sẽ quản lý các dịch vụ của bệnh nhân
    /// </summary>

    [ApiController]
    [Route("api/[controller]")]
    public class PatientController : ControllerBase
    {
        private readonly IPatientService _patientService;

        /// <summary>
        /// khởi tạo PatientController với IPatientService được tiêm vào
        /// </summary>
        public PatientController(IPatientService patientService)
        {
            _patientService = patientService;
        }

        ///<summary>
        ///lấy thông của bản thân
        ///</summary>   
        [HttpGet("my-profile")]
        public async Task<IActionResult> GetMyProfile()
        {
            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userIdString))
            {
                return Unauthorized(new { Message = "Token không hợp lệ hoặc đã hết hạn." });
            }
            Guid userId = Guid.Parse(userIdString);
            // Lấy thông tin bệnh nhân từ tầng Service
            var patientProfile = await _patientService.GetMyProfile(userId);
            return Ok(new { Success = true, Data = patientProfile });
        }


        ///<summary>
        /// Cập nhật thông tin cá nhân
        ///</summary>
        [HttpPost("update-profile")]
        public async Task<IActionResult> UpdateProfile([FromBody] UpdatePatientProfileRequest request)
        {
            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userIdString))
            {
                return Unauthorized(new { Message = "Token không hợp lệ hoặc đã hết hạn." });
            }
            Guid userId = Guid.Parse(userIdString);
            bool result = await _patientService.UpdateProfilePatientAsync(userId, request);
            if (result)
            {
                return Ok(new { Success = true, Message = "Cập nhật thông tin cá nhân thành công!" });
            }
            else
            {
                return BadRequest(new { Success = false, Message = "Cập nhật thông tin cá nhân thất bại!" });
            }
        }

        ///<summary>
        ///lấy thông tin bệnh án cũ của bản thân
        ///</summary>   
        
        [HttpPost("my-medical-records")]
        public async Task<IActionResult> GetMyMedicalRecords([FromBody] Guid MedicalRecordID)
        {
            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userIdString))
            {
                return await Task.FromResult<IActionResult>(Unauthorized(new { Message = "Token không hợp lệ hoặc đã hết hạn." }));
            }
            Guid userId = Guid.Parse(userIdString);
            // Lấy thông tin bệnh án từ tầng Service
            var medicalRecords =  await _patientService.GetMedicalRecordAsync(userId, MedicalRecordID);
            return await Task.FromResult<IActionResult>(Ok(new { Success = true, Data = medicalRecords }));
        }
    }
}
