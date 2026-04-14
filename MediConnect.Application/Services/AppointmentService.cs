using MediConnect.Application.DTOs;
using MediConnect.Application.DTOs.Request;
using MediConnect.Application.DTOs.Response;
using MediConnect.Application.Interfaces;
using MediConnect.Domain.Entities;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Security.Claims;
using System.Text;
using System.Threading;

namespace MediConnect.Application.Services
{
    public class AppointmentService : IAppointmentService
    {
        private readonly IGenericRepository<Appointment> _appointmentRepository;
        private readonly IGenericRepository<Patient> _patientRepository;
        private readonly IGenericRepository<Department> _departmentRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IGenericRepository<Doctor> _doctorRepository;
        private readonly IGenericRepository<DoctorSchedule> _scheduleRepository;
        private static readonly ConcurrentDictionary<string, SemaphoreSlim> _locks = new();

        public AppointmentService(IGenericRepository<Appointment> appointmentRepository, IGenericRepository<Patient> patientRepository,
            IGenericRepository<Department> departmentRepository, IUnitOfWork unitOfWork, IGenericRepository<Doctor> doctorRepository, IGenericRepository<DoctorSchedule> scheduleRepository)
        {
            _appointmentRepository = appointmentRepository;
            _patientRepository = patientRepository;
            _departmentRepository = departmentRepository;
            _doctorRepository = doctorRepository;
            _scheduleRepository = scheduleRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<List<GetAppointment>> GetAllAppointment(Guid Id)
        {
            var allAppointment = await _appointmentRepository.FindAsync(
                t => t.PatientId == Id,
                t => t.Patient,
                t => t.Department,
                t => t.Doctor);
            var myAppointmet = allAppointment
                .OrderByDescending(t => t.AppointmentDate)
                .Select(a => new GetAppointment
                {
                    PatientName = a.Patient?.FullName ?? "N/A",
                    DepartmentName = a.Department?.Name ?? "Khoa đã xóa",
                    DoctorName = a.Doctor?.FullName ?? "Chưa xếp bác sĩ",
                    AppointmentId = a.Id

                }).ToList();

            return myAppointmet;
        }

        public async Task<int> CheckInPatientAsync(Guid appointmentId, Guid currentPatientId)
        {
            var lockKey = $"appointment_checkin_{appointmentId}";
            var semaphore = _locks.GetOrAdd(lockKey, _ => new SemaphoreSlim(1, 1));
            await semaphore.WaitAsync();
            try
            {
                var appointment = await _appointmentRepository.GetByIdAsync(appointmentId);
                if (appointment == null)
                {
                    throw new KeyNotFoundException("Không tìm thấy lịch hẹn");
                }
                if (appointment.PatientId != currentPatientId)
                {
                    throw new UnauthorizedAccessException("Cảnh báo bảo mật: Bạn không có quyền Check-in cho lịch khám của người khác!");
                }

                if (appointment.QueueNumber.HasValue)
                {
                    return appointment.QueueNumber.Value;
                }

                var targetDate = appointment.AppointmentDate.Date;
                var nextDate = targetDate.AddDays(1);

                var existingAppointments = await _appointmentRepository.FindAsync(
                    t => t.DepartmentId == appointment.DepartmentId
                    && t.AppointmentDate >= targetDate
                    && t.AppointmentDate < nextDate
                    && t.QueueNumber.HasValue);

                int queueNumber = existingAppointments.Any()
                    ? existingAppointments.Max(a => a.QueueNumber!.Value) + 1
                    : 1;

                appointment.CheckIn(queueNumber);
                await _unitOfWork.SaveChangesAsync();

                return queueNumber;
            }
            finally
            {
                semaphore.Release();
            }
        }

        public async Task<Guid> CreareAppoimentAsync(Guid PatientId, CreateAppointmentRequest request)
        {
            if (request.AppointmentDate.Date < DateTime.UtcNow.Date)
            {
                throw new InvalidOperationException("Lỗi nghiệp vụ: Ngày hẹn không được phép là ngày trong quá khứ!");
            }
            var department = await _departmentRepository.GetByIdAsync(request.DepartmentId);
            if (department == null)
            {
                throw new KeyNotFoundException($"Không có khoa với id:{request.DepartmentId} ");
            }
            var requestedDate = request.AppointmentDate.Date;
            var requestedTime = request.AppointmentDate.TimeOfDay;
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
                // lấy tất cả các ca của bác sĩ đó trong ngày mà bệnh nhân chọn
                var schedules = await _scheduleRepository.FindAsync(
                t => t.DoctorId == request.DoctorId.Value
                && t.ScheduleDate == requestedDate);
                // Kiểm tra xem có ca nào phù hợp với thời gian mà bệnh nhân chọn không
                var validSchedule = schedules.FirstOrDefault(s => s.StartTime <= requestedTime && s.EndTime > requestedTime);

                if (validSchedule == null) throw new InvalidOperationException($"Lỗi nghiệp vụ: Bác sĩ {doctor.FullName} không có lịch làm việc vào thời gian bạn chọn!");


                var lockKey = $"doctor_slot_{request.DoctorId.Value}_{requestedDate:yyyyMMdd}_{validSchedule.StartTime:hh\\:mm}_{validSchedule.EndTime:hh\\:mm}";
                var semaphore = _locks.GetOrAdd(lockKey, _ => new SemaphoreSlim(1, 1));
                await semaphore.WaitAsync();
                try
                {
                    var existingAppointments = await _appointmentRepository.FindAsync(
                        t => t.DoctorId == request.DoctorId.Value
                        && t.AppointmentDate.Date == requestedDate
                        && t.AppointmentDate.TimeOfDay >= validSchedule.StartTime
                        && t.AppointmentDate.TimeOfDay < validSchedule.EndTime);

                    if (existingAppointments.Count() >= validSchedule.MaxAppointments)
                    {
                        throw new InvalidOperationException($"Lỗi nghiệp vụ: Ca làm việc của Bác sĩ {doctor.FullName} vào thời gian bạn chọn đã đầy! Vui lòng chọn thời gian khác.");
                    }

                    var appointment = new Appointment
                    (
                        PatientId,
                        request.DepartmentId,
                        request.DoctorId,
                        request.AppointmentDate
                    );

                    await _appointmentRepository.AddAsync(appointment);
                    await _unitOfWork.SaveChangesAsync();
                    return appointment.Id;
                }
                finally
                {
                    semaphore.Release();
                }
            }
            else
            {
                // Tạm thời hệ thống yêu cầu chọn Bác sĩ để check Lịch. (Có thể làm tính năng auto-assign ở phase sau)
                throw new ArgumentException("Hệ thống hiện tại yêu cầu bạn phải chọn Bác sĩ để đối chiếu lịch làm việc.");
            }
        }

        // Hàm lấy số bệnh nhân đang chờ khám của một bác sĩ
        public async Task<List<WaitingPatientResponse>> GetWaitingPatientsForDoctorAsync(Guid doctorId)
        {
            var today = DateTime.UtcNow.Date;
            var tomorrow = today.AddDays(1);

            var waitingPatients = await _appointmentRepository.FindAsync(
                t => t.DoctorId == doctorId
                && t.AppointmentDate >= today
                && t.AppointmentDate < tomorrow
                && t.QueueNumber.HasValue, // Chỉ lấy những bệnh nhân đã Check-in (có số thứ tự)
                t => t.Patient
                );
            if(waitingPatients == null || !waitingPatients.Any())
            {
                throw new KeyNotFoundException($"Không tìm thấy lịch hẹn nào cho bác sĩ với id: {doctorId}");
            }

            var response = waitingPatients
                .OrderBy(t=> t.QueueNumber) // Sắp xếp theo thời gian hẹn để bác sĩ biết ai đến trước ai đến sau
                .Select(a => new WaitingPatientResponse
                {
                    AppointmentId = a.Id,
                    PatientName = a.Patient.FullName,
                    QueueNumber = a.QueueNumber.Value,
                    AppointmentTime = a.AppointmentDate.TimeOfDay
                }).ToList();

            return response;
        }

        public async Task<List<MedicalHistoryResponse>> GetPatientMedicalHistoryAsync(Guid patientId)
        {
            var historys= await _appointmentRepository.FindAsync(
                t => t.PatientId == patientId && t.Status == AppointmentStatus.Completed, // Chỉ lấy những lịch hẹn đã cxong
                t => t.Department,
                t => t.Doctor,
                t => t.MedicalRecord
                );
            return historys
                .OrderByDescending(t => t.AppointmentDate)
                .Select(h => new MedicalHistoryResponse
                {
                    AppointmentId = h.Id,
                    AppointmentDate = h.AppointmentDate,
                    DepartmentName = h.Department?.Name ?? "N/A",
                    DoctorName = h.Doctor != null ? h.Doctor.FullName : "chưa xắp xếp",
                    Symptoms = h.MedicalRecord?.Symptoms ?? "N/A",
                    Diagnosis = h.MedicalRecord?.Diagnosis ?? "N/A",
                    Prescription = h.MedicalRecord?.Prescription ?? "N/A"
                }).ToList();
        }

        //Update: Tính năng đổi lịch hẹn (Reschedule)
        public async Task<bool> RescheduleAppointmentAsync(Guid patientId, RescheduleRequest request)
        {
            // 1. Tìm lịch hẹn & Kiểm tra quyền (Chống IDOR)
            var appointment = await _appointmentRepository.GetByIdAsync(request.AppointmentId);
            if (appointment == null) throw new KeyNotFoundException("Không tìm thấy lịch hẹn này.");
            if (appointment.PatientId != patientId) throw new UnauthorizedAccessException("Bạn không có quyền đổi lịch của người khác!");
            if (request.NewAppointmentDate.Date < DateTime.UtcNow.Date)
            {
                throw new InvalidOperationException("Không thể đổi lịch sang ngày trong quá khứ.");
            }
            if (request.NewAppointmentDate <= appointment.AppointmentDate)
            {
                throw new InvalidOperationException("Ngày hẹn mới phải lớn hơn ngày hẹn hiện tại.");
            }

            // 2. Tách Ngày và Giờ MỚI
            var requestedDate = request.NewAppointmentDate.Date;
            var requestedTime = request.NewAppointmentDate.TimeOfDay;

            // 3. TÌM CA LÀM VIỆC MỚI CỦA BÁC SĨ ĐÓ
            if (!appointment.DoctorId.HasValue) throw new InvalidOperationException("Lịch hẹn này chưa được xếp bác sĩ.");

            var schedules = await _scheduleRepository.FindAsync(
                s => s.DoctorId == appointment.DoctorId.Value && s.ScheduleDate == requestedDate);

            var validSchedule = schedules.FirstOrDefault(s =>
                requestedTime >= s.StartTime && requestedTime < s.EndTime);

            if (validSchedule == null)
            {
                throw new InvalidOperationException($"Bác sĩ không có ca làm việc vào giờ này trong ngày {requestedDate:dd/MM/yyyy}.");
            }

            // 4. ĐẾM SLOT CỦA CA MỚI
            var existingAppointmentsInSlot = await _appointmentRepository.FindAsync(
                a => a.DoctorId == appointment.DoctorId.Value
                  && a.AppointmentDate.Date == requestedDate
                  && a.AppointmentDate.TimeOfDay >= validSchedule.StartTime
                  && a.AppointmentDate.TimeOfDay < validSchedule.EndTime
                  && a.Id != appointment.Id);

            if (existingAppointmentsInSlot.Count() >= validSchedule.MaxAppointments)
            {
                throw new InvalidOperationException("Rất tiếc! Ca làm việc này đã nhận đủ bệnh nhân. Vui lòng chọn giờ khác.");
            }

            // 5. Mọi thứ hợp lệ -> Cho phép đổi giờ
            appointment.Reschedule(request.NewAppointmentDate);
            await _unitOfWork.SaveChangesAsync();

            return true;
        }
    }
    }
