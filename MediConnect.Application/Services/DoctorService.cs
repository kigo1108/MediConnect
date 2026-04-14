using MediConnect.Application.DTOs.Request;
using MediConnect.Application.DTOs.Response;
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
            if (appointment == null)
            {
                throw new KeyNotFoundException("Không tìm thấy cuộc hẹn này trong hệ thống!");
            }
            if (!appointment.DoctorId.HasValue || appointment.Doctor == null)
            {
                throw new InvalidOperationException("Lịch hẹn này chưa được xếp bác sĩ.");
            }
            if (appointment.DoctorId != DoctorID)
            {
                throw new InvalidOperationException("Bạn không có quyền ghi bệnh án này");
            }
            if (appointment.Patient == null)
            {
                throw new InvalidOperationException("Không tìm thấy thông tin bệnh nhân của lịch hẹn.");
            }
            appointment.StartConsultation();
            var medicalRecord = new MedicalRecord(request.AppointmentId, appointment.Doctor.FullName, request.Symptoms, request.Diagnosis, request.Prescription);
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
                DoctorId = d.DoctoId,
                FullName = d.FullName,
                specialName = d.Specialty,
                DepartmentName = d.Department != null ? d.Department.Name : "Chưa phân khoa"
            }).ToList();

        }

        public async Task<bool> UpdateDoctorAsync(UpdateDoctorRequest request)
        {
            var doctor = await _doctorRepository.GetByIdAsync(request.Id);
            if (doctor == null) throw new KeyNotFoundException("Không tìm thấy bác sĩ này trong hệ thống!");
            var department = await _departmentRepository.GetByIdAsync(request.DepartmentId);
            if (department == null) throw new KeyNotFoundException("Không tìm thấy Khoa này trong hệ thống!");
            doctor.Update(request.Specialty, request.DepartmentId);
            await _unitOfWork.SaveChangesAsync();
            return true;
        }
        public async Task<bool> MarkMedicalRecordAsync(Guid medicalRecordId)
        {
            var medicalRecord = await _medicalRecordRepository.GetByIdAsync(medicalRecordId);
            if (medicalRecord == null) throw new KeyNotFoundException("Không tìm thấy bệnh án này trong hệ thống!");
            if (medicalRecord.Status != RecordStatus.Draft) throw new InvalidOperationException("Chỉ được phép khóa bệnh án ở trạng thái nháp");
            medicalRecord.LockRecord();
            await _unitOfWork.SaveChangesAsync();
            return true;
        }
        public async Task<bool> UpdateMedicalRecordAsync(Guid doctorId, UpdateMedicalRecord request)
        {
            var medicalRecord = await _medicalRecordRepository.GetByIdAsync(request.Id);
            if (medicalRecord == null) throw new KeyNotFoundException("Không tìm thấy bệnh án này trong hệ thống!");
            if (medicalRecord.Status !=RecordStatus.Draft) throw new InvalidOperationException("Chỉ được phép sửa bệnh án ở trạng thái nháp");
            var doctor = await _doctorRepository.GetByIdAsync(doctorId);
            if (doctor == null) throw new KeyNotFoundException("Không tìm thấy bác sĩ này trong hệ thống!");
            medicalRecord.UpdateDiagnosis(doctor.FullName, request.Diagnosis, request.Prescription);
            await _unitOfWork.SaveChangesAsync();
            return true;
        }
    }
}
