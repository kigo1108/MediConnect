using MediConnect.Application.DTOs;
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
        private readonly IUnitOfWork _unitOfWork;

        public DepartmentService(IGenericRepository<Department> departmentRepository, IUnitOfWork unitOfWork)
        {
            _departmentRepository = departmentRepository;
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
            var departments = await _departmentRepository.GetAllAsync();

            return departments.Select(d => new DepartmentResponse
            {
                Id = d.Id,
                Name = d.Name,
                Description = d.Description,
            }).ToList();
        }
    }
    
}
