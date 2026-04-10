using MediConnect.Application.DTOs;
using MediConnect.Application.Interfaces;
using MediConnect.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Text;

namespace MediConnect.Application.Services
{
    public class AppointmentService : IAppointmentService
    {
        private readonly IGenericRepository<Appointment> _appointmentRepository;
        private readonly IGenericRepository<Patient> _patientRepository;
        private readonly IGenericRepository<Department> _departmentRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IGenericRepository<Doctor> _doctorRepository;

        public AppointmentService(IGenericRepository<Appointment> appointmentRepository , IGenericRepository<Patient> patientRepository, IGenericRepository<Department> departmentRepository, IUnitOfWork unitOfWork, IGenericRepository<Doctor> doctorRepository)
        {
            _appointmentRepository = appointmentRepository;
            _patientRepository = patientRepository;
            _departmentRepository = departmentRepository;
            _doctorRepository = doctorRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<List<GetAppointment>> GetAllAppointment(Guid Id)
        {
            var allAppointment = await _appointmentRepository.FindAsync(
                t=>t.PatientId == Id,
                t=>t.Patient,
                t=>t.Department,
                t=>t.Doctor);
            var myAppointmet = allAppointment
                .OrderByDescending(t => t.AppointmentDate)
                .Select(a => new GetAppointment
                {
                    PatientName = a.Patient.FullName,
                    DepartmentName = a.Department.Name,
                    DoctorName = a.Doctor != null ? a.Doctor.FullName : "chưa xắp xếp",
                    AppointmentId =a.Id

                }).ToList();

            return myAppointmet;
        }

        public async Task<int> CheckInPatientAsync(Guid appointmentId, Guid currentPatientId)
        {
            var appointment = await _appointmentRepository.GetByIdAsync(appointmentId);
            if (appointment == null)
            {
                throw new KeyNotFoundException("Không tìm thấy lịch hẹn");
            }
            if (appointment.PatientId != currentPatientId)
            {
                // Nếu ID trong Token không khớp với ID chủ nhân của lịch hẹn -> Đá văng!
                throw new UnauthorizedAccessException("Cảnh báo bảo mật: Bạn không có quyền Check-in cho lịch khám của người khác!");
            }
            // 1. CHẶN SPAM CLICK: Nếu bệnh nhân đã có số rồi thì trả về luôn số đó
            if (appointment.QueueNumber.HasValue)
            {
                return appointment.QueueNumber.Value;
            }

            // 2. XỬ LÝ MÚI GIỜ: Chỉ đếm những người có cùng ngày khám với lịch hẹn này
            var targetDate = appointment.AppointmentDate.Date;
            var nextDate = targetDate.AddDays(1);

            // 3. TÌM KIẾM ĐÚNG CHUẨN (Thêm dấu >=)
            var existingAppointments = await _appointmentRepository.FindAsync(
                t => t.DepartmentId == appointment.DepartmentId
                && t.AppointmentDate >= targetDate // Sửa > thành >=
                && t.AppointmentDate < nextDate
                && t.QueueNumber.HasValue);

            var existingQueues = existingAppointments
                .Select(a => a.QueueNumber.Value)
                .ToList();

            // 4. Lấy số lớn nhất + 1, nếu chưa có ai thì là số 1
            int queueNumber = existingQueues.Any() ? existingQueues.Max() + 1 : 1;

            appointment.CheckIn(queueNumber);
            await _unitOfWork.SaveChangesAsync();

            return queueNumber;
        }

        public async Task<Guid> CreareAppoimentAsync(Guid PatientId, CreateAppointmentRequest request)
        {
            
            var department= await _departmentRepository.GetByIdAsync(request.DepartmentId);
            if (department == null)
            {
                throw new KeyNotFoundException($"Không có khoa với id:{request.DepartmentId} ");
            }
            if (request.DoctorId.HasValue) // Nếu người dùng có chọn Bác sĩ
            {
                var doctor = await _doctorRepository.GetByIdAsync(request.DoctorId.Value);
                if (doctor == null)
                {
                    throw new KeyNotFoundException("Bác sĩ bạn chọn không tồn tại trong hệ thống.");
                }

                // Kiểm tra xem Bác sĩ này có nằm trong Khoa mà bệnh nhân vừa chọn không?
                if (doctor.DepartmentId != request.DepartmentId)
                {
                    throw new InvalidOperationException($"Lỗi nghiệp vụ: Bác sĩ {doctor.FullName} không làm việc tại Khoa {department.Name}!");
                }
            }


            var appointment =new Appointment
            (
                PatientId,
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
