using MediConnect.Application.DTOs.Request;
using MediConnect.Application.DTOs.Response;
using MediConnect.Application.Interfaces;
using MediConnect.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace MediConnect.Application.Services
{
    public class DepartmentService : IDepartmentService
    {
        private readonly IGenericRepository<Department> _departmentRepository;
        private readonly IGenericRepository<Appointment> _appointmentRepository;
        private readonly IUnitOfWork _unitOfWork;

        public DepartmentService(IGenericRepository<Department> departmentRepository, IGenericRepository<Appointment> appointmentRepository, IUnitOfWork unitOfWork)
        {
            _departmentRepository = departmentRepository;
            _appointmentRepository = appointmentRepository;
            _unitOfWork = unitOfWork;
        }
        public async Task<Guid> CreateDepartmentAsync(CreateDepartmentRequest request)
        {
            // 1. Kiểm tra trùng lặp: Không cho phép tạo 2 khoa "Tim mạch"
            var existingDepartments = await _departmentRepository.FindAsync(d => d.Name.ToLower() == request.Name.ToLower());
            if (existingDepartments.Any())
            {
                throw new InvalidOperationException($"Khoa '{request.Name}' đã tồn tại trong hệ thống!");
            }

            // 2. Tạo Entity mới (Kiểm tra lại Constructor của class Department để truyền cho đúng nhé)
            var newDepartment = new Department(request.Name, request.Description);

            await _departmentRepository.AddAsync(newDepartment);
            await _unitOfWork.SaveChangesAsync();

            return newDepartment.Id;
        }

        public async Task<List<DepartmentResponse>> GetAllDepartmentsAsync()
        {
            var departments = await _departmentRepository.GetAllWithDeletedAsync();

            return departments.Select(d => new DepartmentResponse
            {
                Id = d.Id,
                Name = d.Name,
                Description = d.Description,
                IsDeleted = d.IsDeleted
            }).ToList();
        }

        public async Task<bool> UpdateDepartmentAsync(UpdateDepartmentRequest request)
        {
            //1. tìm khoa cần cập nhật
            var department = await _departmentRepository.GetByIdAsync(request.Id);
            if (department == null) 
            {
                throw new KeyNotFoundException($"Không tìm thấy khoa với Id: {request.Id}");
            }
            //2. Kiểm tra trùng lặp tên khoa
            var duplicateDepartments = await _departmentRepository.FindAsync(d => d.Name.ToLower() == request.Name.ToLower() && d.Id != request.Id);
            if (duplicateDepartments.Any())
            {
                throw new InvalidOperationException($"Khoa '{request.Name}' đã tồn tại trong hệ thống!");
            }

            //3. Cập nhật thông tin khoa
            department.Update(request.Name, request.Description);
            await _unitOfWork.SaveChangesAsync();
            return true;

        }

        // 4. Xóa khoa (Soft Delete)
        public async Task<bool> DeleteDepartmentAsync(Guid id)
        {
            // 1. Tìm khoa cần xóa
            var department = await _departmentRepository.GetByIdAsync(id);
            if (department == null)
            {
                throw new KeyNotFoundException("Không tìm thấy Khoa này trong hệ thống!");
            }
            
            var activeAppointments = await _appointmentRepository.CountAsync(a => a.DepartmentId == id 
            && (a.Status == AppointmentStatus.Scheduled || a.Status == AppointmentStatus.InProgress|| a.Status== AppointmentStatus.CheckedIn));

            if (activeAppointments > 0)
            {
                // Nếu còn bệnh nhân, ném lỗi về để Frontend hiển thị Alert
                throw new InvalidOperationException(
                    $"Không thể xóa khoa '{department.Name}' vì hiện đang có {activeAppointments} bệnh nhân đang trong quá trình đặt lịch hoặc khám bệnh!");
            }

            // (Tùy chọn nâng cao): Bạn có thể kiểm tra xem Khoa này có Bác sĩ nào không,
            // Nếu có Bác sĩ đang hoạt động thì cấm xóa!

            // 2. Chuyển trạng thái sang "Đã xóa"
            department.SoftDelete();

            // 3. Lưu lại thay đổi (Tuyệt đối không dùng lệnh _repository.Remove ở đây)
            await _unitOfWork.SaveChangesAsync();

            return true;
        }

        public async Task<bool> RestoreDepartmentAsync(Guid id)
        {
            var department = await _departmentRepository.GetByIdWithDeletedAsync(id);

            if (department == null)
            {
                throw new KeyNotFoundException("Không tìm thấy Khoa để khôi phục!");
            }

            department.Restore();

            await _unitOfWork.SaveChangesAsync();
            return true;
        }
    }
    
}
