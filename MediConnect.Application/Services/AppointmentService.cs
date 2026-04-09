using MediConnect.Application.DTOs;
using MediConnect.Application.Interfaces;
using MediConnect.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace MediConnect.Application.Services
{
    public class AppointmentService : IAppointmentService
    {
        private readonly IGenericRepository<Appointment> _appointmentRepository;
        private readonly IGenericRepository<Patient> _patientRepository;
        private readonly IGenericRepository<Department> _departmentRepository;
        private readonly IUnitOfWork _unitOfWork;
        public AppointmentService(IGenericRepository<Appointment> appointmentRepository , IGenericRepository<Patient> patientRepository, IGenericRepository<Department> departmentRepository, IUnitOfWork unitOfWork)
        {
            _appointmentRepository = appointmentRepository;
            _patientRepository = patientRepository;
            _departmentRepository = departmentRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task CheckInPatientAsync(Guid appointmentId, int queueNumber)
        {
            var appointment = await _appointmentRepository.GetByIdAsync(appointmentId);
            if (appointment == null)
            {
                throw new KeyNotFoundException("Không tìm thấy lịch hẹn");
            }
            appointment.CheckIn(queueNumber);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task<Guid> CreareAppoimentAsync(CreateAppointmentRequest request)
        {
            var patient = await _patientRepository.GetByIdAsync(request.PatientId);
            if (patient == null)
            {
                throw new KeyNotFoundException($"Không có bệnh nhân với id:{request.PatientId} ");
            }
            var department= await _departmentRepository.GetByIdAsync(request.DepartmentId);
            if (department == null)
            {
                throw new KeyNotFoundException($"Không có khoa với id:{request.DepartmentId} ");
            }

            var  appointment =new Appointment
            (
                request.PatientId,
                request.DepartmentId,
                request.DoctorId,
                request.AppointmentDate
            );

            await _appointmentRepository.AddAsync( appointment );
            await _unitOfWork.SaveChangesAsync();
            return appointment.Id;
        }
    }
}
