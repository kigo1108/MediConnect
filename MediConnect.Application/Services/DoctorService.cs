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
        private readonly IGenericRepository<Appointment> _appointmentRepository;
        private readonly IGenericRepository<MedicalRecord> _medicalRecordRepository;
        private readonly IUnitOfWork _unitOfWork;

        public DoctorService(IGenericRepository<Doctor> doctorRepository, IGenericRepository<Department> departmentRepository, IUnitOfWork unitOfWork, IGenericRepository<Appointment> appointmentRepository, IGenericRepository<MedicalRecord> medicalRecordRepository)
        {
            _doctorRepository = doctorRepository;
            _departmentRepository = departmentRepository;
            _unitOfWork = unitOfWork;
            _appointmentRepository = appointmentRepository;
            _medicalRecordRepository = medicalRecordRepository;
        }

        public async Task<MedicalResponse> CompleteExaminationAsync(Guid DoctorID, CreateMedicalRecordRequest request)
        {
            var appointments = await _appointmentRepository.FindAsync(
                                    a => a.Id == request.AppointmentId,
                                    a => a.Doctor, // Nạp thông tin bác sĩ
                                    a => a.Patient // Nạp thông tin bệnh nhân
                                );
            var appointment = appointments.FirstOrDefault();
            if (appointment == null) {
                throw new KeyNotFoundException("Không tìm thấy cuộc hẹn này trong hệ thống!");
            }
            if(appointment.DoctorId != DoctorID) {
                throw new InvalidOperationException("Bạn không có quyền ghi bệnh án này");
            }
            appointment.StartConsultation();
            var medicalRecord = new MedicalRecord(request.AppointmentId, request.Symptoms, request.Diagnosis, request.Prescription);
            medicalRecord.LockRecord();
            await _medicalRecordRepository.AddAsync(medicalRecord);
            appointment.Complete();
            await _unitOfWork.SaveChangesAsync();
            return new MedicalResponse

            {
                    
                id = medicalRecord.Id,

                AppointmentId = medicalRecord.AppointmentId,

                DoctorName = appointment.Doctor.FullName,

                PatientName = appointment.Patient.FullName,

                Symptoms = medicalRecord.Symptoms,

                Diagnosis = medicalRecord.Diagnosis,

                Prescription = medicalRecord.Prescription,

                RecordStatus = medicalRecord.Status

            };

        }



        //public async Task<Guid> CreateDoctorAsync(AssignRoleRequest request)
        //{
        //    var department = await _departmentRepository.GetByIdAsync(request.DepartmentId);
        //    if (department == null) throw new KeyNotFoundException("Không tìm thấy Khoa này trong hệ thống!");
        //    var existingDoctors = await _doctorRepository.FindAsync(d => d.DoctoId == request.DoctorId);
        //    if (existingDoctors.Any()) throw new InvalidOperationException($"Mã bác sĩ '{request.DoctorId}' đã tồn tại. Vui lòng nhập mã khác!");
        //    var newDoctor = new Doctor(request.FullName,request.DoctorId, request.Specialty, request.DepartmentId);
        //    await _doctorRepository.AddAsync(newDoctor);
        //    await _unitOfWork.SaveChangesAsync();

        //    return newDoctor.Id;
        //}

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
