using MediConnect.Application.DTOs;
using MediConnect.Application.Interfaces;
using MediConnect.Domain.Entities;
using System;
using System.Collections.Generic;
using System.IO.Pipes;
using System.Text;

namespace MediConnect.Application.Services
{
    public class DoctorService : IDoctorService
    {
        private readonly IGenericRepository<Doctor> _doctorRepository;
        private readonly IGenericRepository<Department> _departmentRepository;
        private readonly IUnitOfWork _unitOfWork;

        public DoctorService(IGenericRepository<Doctor> doctorRepository, IGenericRepository<Department> departmentRepository, IUnitOfWork unitOfWork)
        {
            _doctorRepository = doctorRepository;
            _departmentRepository = departmentRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Guid> CreateDoctorAsync(CreateDoctorRequest request)
        {
            var department = await _departmentRepository.GetByIdAsync(request.DepartmentId);
            if (department == null) throw new KeyNotFoundException("Không tìm thấy Khoa này trong hệ thống!");
            var existingDoctors = await _doctorRepository.FindAsync(d => d.DoctoId == request.DoctorId);
            if (existingDoctors.Any()) throw new InvalidOperationException($"Mã bác sĩ '{request.DoctorId}' đã tồn tại. Vui lòng nhập mã khác!");
            var newDoctor = new Doctor(request.DoctorId, request.FullName, request.Specialty, request.DepartmentId);
            await _doctorRepository.AddAsync(newDoctor);
            await _unitOfWork.SaveChangesAsync();

            return newDoctor.Id;
        }

        public async Task<List<DoctorResponse>> GetAllDoctorsAsync()
        {
            var doctors = await _doctorRepository.FindAsync(
                d => true,
                d => d.Department);
            return doctors.Select(d => new DoctorResponse
            {
                Id = d.Id,
                DoctorId=d.DoctoId,
                FullName = d.FullName,
                specialName = d.Specialty,
                DepartmentName = d.Department != null ? d.Department.Name : "Chưa phân khoa"
            }).ToList();

        }
    }
}
