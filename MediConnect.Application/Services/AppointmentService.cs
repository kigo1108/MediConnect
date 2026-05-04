using MediConnect.Application.DTOs;
using MediConnect.Application.DTOs.Request;
using MediConnect.Application.DTOs.Response;
using MediConnect.Application.Interfaces;
using MediConnect.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Net.WebSockets;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Security.Claims;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace MediConnect.Application.Services
{
    public class AppointmentService : IAppointmentService
    {
        private readonly IGenericRepository<Appointment> _appointmentRepository;
        private readonly IGenericRepository<Department> _departmentRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IGenericRepository<Doctor> _doctorRepository;
        private readonly IGenericRepository<DoctorSchedule> _scheduleRepository;
        private readonly INotificationService _notificationService;

        public AppointmentService(IGenericRepository<Appointment> appointmentRepository, IGenericRepository<Patient> patientRepository,
            IGenericRepository<Department> departmentRepository, IUnitOfWork unitOfWork, IGenericRepository<Doctor> doctorRepository,
            IGenericRepository<DoctorSchedule> scheduleRepository, INotificationService notificationService)
        {
            _appointmentRepository = appointmentRepository;
            _departmentRepository = departmentRepository;
            _doctorRepository = doctorRepository;
            _scheduleRepository = scheduleRepository;
            _unitOfWork = unitOfWork;
            _notificationService = notificationService;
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
                    AppointmentDate = a.AppointmentDate,
                    DoctorName = a.Doctor?.FullName ?? "Chưa xếp bác sĩ",
                    AppointmentId = a.Id,
                    QueueNumber = a.QueueNumber,
                    Status = a.Status.ToString()

                }).ToList();

            return myAppointmet;
        }

        public async Task<int> CheckInPatientAsync(Guid appointmentId, Guid currentPatientId)
        {
            //1. KHỞI ĐỘNG TRANSACTION BẢO VỆ CẤP ĐỘ CAO NHẤT (Khóa Database)
            // Serializable sẽ ép các luồng (Thread) phải chạy nối đuôi nhau, không được chạy song song.
            await _unitOfWork.BeginTransactionAsync(IsolationLevel.Serializable);
            try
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
                var today = DateTime.UtcNow.AddHours(7).Date;
                var targetDate = appointment.AppointmentDate.Date;

                if (targetDate > today)
                {
                    throw new InvalidOperationException("Chưa đến ngày khám. Bạn chỉ được phép Check-in vào đúng ngày đã hẹn!");
                }
                if (targetDate < today)
                {
                    throw new InvalidOperationException("Lịch hẹn này đã qua hạn. Không thể Check-in được nữa!");
                }
                // 1. CHẶN SPAM CLICK: Nếu bệnh nhân đã có số rồi thì trả về luôn số đó
                if (appointment.QueueNumber.HasValue)
                {
                    return appointment.QueueNumber.Value;
                }

                // 2. XỬ LÝ MÚI GIỜ: Chỉ đếm những người có cùng ngày khám với lịch hẹn này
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
                // lưu số và chốt giao dịch (nhả khóa Database)
                await _unitOfWork.CommitTransactionAsync();
                await _notificationService.SendNotificationAsync(appointment.PatientId, "Check In", $"Bệnh nhân {appointment.Patient.FullName} " +
                    $"đã hoàn tất check-in và đang chờ khám. Số thứ tự:{queueNumber}", "Appointment");
                return queueNumber;
            }
            catch (Exception)
            {
                //3.NẾU CÓ LỖI(Ví dụ: Timeout do đợi khóa quá lâu), HỦY MỌI THỨ
                await _unitOfWork.RollBackTransactionAsync();
                throw; // Bắn lỗi ra cho Controller xử lý
            }
        }


        public async Task<Guid> CreateAppoimentAsync(Guid PatientId, CreateAppointmentRequest request)
        {
            // khóa tránh trường hợp nhiều ng cùng tạo vào ca còn 1 slot
            await _unitOfWork.BeginTransactionAsync(IsolationLevel.Serializable);
            try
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

                if (!request.DoctorId.HasValue) { throw new ArgumentException("Hệ thống hiện tại yêu cầu bạn phải chọn Bác sĩ để đối chiếu lịch làm việc."); }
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


                // Đếm trong ca đó có bao nhiêu bệnh nhân đã đặt lịch hẹn rồi
                var existingAppointments = await _appointmentRepository.FindAsync(t => t.ScheduleId == validSchedule.Id);


                // Nếu số lượng đã đạt max thì không cho đặt nữa
                if (existingAppointments.Count() >= validSchedule.MaxAppointments)
                {
                    throw new InvalidOperationException($"Lỗi nghiệp vụ: Ca làm việc của Bác sĩ {doctor.FullName} vào thời gian bạn chọn đã đầy! Vui lòng chọn thời gian khác.");
                }


                // Lưu vào database
                var appointment = new Appointment
                (
                    PatientId,
                    request.DepartmentId,
                    request.DoctorId,
                    validSchedule.Id,
                    request.AppointmentDate
                );

                await _appointmentRepository.AddAsync(appointment);
                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitTransactionAsync();

                await _notificationService.SendNotificationAsync(PatientId,"Đặt lịch", $"Bạn đã đặt lịch thành công với Bác sĩ {doctor.FullName} Vào Lúc {request.AppointmentDate}", "Đặt Lịch");
                return appointment.Id;
            }
            catch (Exception)
            {
                await _unitOfWork.RollBackTransactionAsync();
                throw;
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
                && t.QueueNumber.HasValue
                && t.Status == AppointmentStatus.CheckedIn, // Chỉ lấy những bệnh nhân đã Check-in (có số thứ tự)
                t => t.Patient
                );
            var response = waitingPatients
                .OrderBy(t => t.QueueNumber) // Sắp xếp theo thời gian hẹn để bác sĩ biết ai đến trước ai đến sau
                .Select(a => new WaitingPatientResponse
                {
                    AppointmentId = a.Id,
                    PatientName = a.Patient.FullName,
                    QueueNumber = a.QueueNumber.Value,
                    AppointmentTime = a.AppointmentDate.TimeOfDay
                }).ToList();

            return response;
        }

        // Hàm lấy lịch sử khám bệnh của một bệnh nhân
        public async Task<List<MedicalHistoryResponse>> GetPatientMedicalHistoryAsync(Guid patientId)
        {
            var historys = await _appointmentRepository.FindWithDeletedAsync(
                t => t.PatientId == patientId && t.MedicalRecord.Status == RecordStatus.Completed, // Chỉ lấy những lịch hẹn đã cxong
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
                    DepartmentName = h.Department != null
                ? (h.Department.IsDeleted ? $"{h.Department.Name} (Đã xóa)" : h.Department.Name)
                : "Khoa không xác định",
                    MedicalRecordId = h.MedicalRecord != null ? h.MedicalRecord.Id : Guid.Empty,
                    DoctorName = h.Doctor != null ? h.Doctor.FullName : "chưa xắp xếp",
                    Symptoms = h.MedicalRecord != null ? h.MedicalRecord.Symptoms : "N/A",
                    Diagnosis = h.MedicalRecord != null ? h.MedicalRecord.Diagnosis : "N/A",
                    //Prescription = h.MedicalRecord != null ? h.MedicalRecord.Prescription : "N/A"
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
                throw new InvalidOperationException("Không thể đổi sang ngày trong quá khứ!");


            if (request.NewAppointmentDate <= appointment.AppointmentDate)
                throw new InvalidOperationException("Ngày mới phải sau ngày hiện tại!");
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
                a => a.ScheduleId == validSchedule.Id && a.Id != appointment.Id);

            if (existingAppointmentsInSlot.Count() >= validSchedule.MaxAppointments)
            {
                throw new InvalidOperationException("Rất tiếc! Ca làm việc này đã nhận đủ bệnh nhân. Vui lòng chọn giờ khác.");
            }

            // 5. Mọi thứ hợp lệ -> Cho phép đổi giờ
            appointment.Reschedule(request.NewAppointmentDate, validSchedule.Id);
            await _appointmentRepository.UpdateAsync(appointment);
            await _unitOfWork.SaveChangesAsync();
            await _notificationService.SendNotificationAsync(patientId, "Đặt lịch", $"Bạn vừa đổi lịch hẹn khám bệnh với Bác sĩ {appointment.Doctor.FullName} từ {appointment.AppointmentDate.TimeOfDay} sang {requestedTime}", "Đặt Lịch");
            return true;
        }

        // Hàm lấy chi tiết một lịch hẹn cụ thể (có thể dùng cho cả bệnh nhân và bác sĩ)
        public async Task<AppointmentReponse> GetAppointmentByIdAsync(Guid appointmentId)
        {
            var appointments = await _appointmentRepository.FindAsync(
                t => t.Id == appointmentId,
                t => t.Patient,
                t => t.Department,
                t => t.Doctor);

            var appointment = appointments.FirstOrDefault();

            if (appointment == null) throw new KeyNotFoundException("Không tìm thấy lịch hẹn này.");

            return new AppointmentReponse
            {
                AppointmentId = appointment.Id,
                PatientId = appointment.PatientId,
                DoctorId = appointment.DoctorId,
                PatientName = appointment.Patient?.FullName ?? "N/A",
                DoctorName = appointment.Doctor?.FullName ?? "N/A",
                DepartmentName = appointment.Department?.Name ?? "N/A",
                AppointmentDate = appointment.AppointmentDate,
                Status = appointment.Status
            };
        }

        public async Task<bool> CancelAppointmentAsync(Guid patientId, Guid appointmentId)
        {
            var appointment = await _appointmentRepository.GetByIdAsync(appointmentId);
            if (appointment == null) throw new KeyNotFoundException("Không tìm thấy lịch hẹn này.");
            if (appointment.PatientId != patientId) throw new UnauthorizedAccessException("Bạn không có quyền hủy lịch của người khác!");
            appointment.Cancel();
            await _appointmentRepository.UpdateAsync(appointment);
            await _unitOfWork.SaveChangesAsync();
            await _notificationService.SendNotificationAsync((Guid)appointment.DoctorId, "Đặt lịch", $"bệnh nhân {appointment.Patient.FullName} đã hủy lịch khám ngày {appointment.AppointmentDate.Date}","Appoinment");
            return true;
        }
    }
}
