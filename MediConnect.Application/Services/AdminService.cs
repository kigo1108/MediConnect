using AutoMapper;
using MediConnect.Application.DTOs.Request;
using MediConnect.Application.DTOs.Response;
using MediConnect.Application.Interfaces;
using MediConnect.Domain.Constants;
using MediConnect.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace MediConnect.Application.Services
{
    public class AdminService : IAdminService
    {
        private readonly IGenericRepository<Patient> _patientRepository;
        private readonly IGenericRepository<Appointment> _appointmentRepository;
        private readonly IGenericRepository<Doctor> _doctorRepository;
        private readonly IGenericRepository<Invoice> _invoiceRepository;
        private readonly IGenericRepository<User> _userRepository;
        private readonly IGenericRepository<Department> _departmentRepository;
        private readonly INotificationService _notificationService;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        public AdminService(IGenericRepository<Patient> patientRepository, IGenericRepository<Appointment> appointmentRepository, IGenericRepository<Doctor> doctorRepository,
            IUnitOfWork unitOfWork, IGenericRepository<Invoice> invoiceRepository, IGenericRepository<User> userRepository, IGenericRepository<Department> departmentRepository,
            INotificationService notificationService, IMapper mapper)
        {
            _patientRepository = patientRepository;
            _appointmentRepository = appointmentRepository;
            _doctorRepository = doctorRepository;
            _invoiceRepository = invoiceRepository;
            _unitOfWork = unitOfWork;
            _userRepository = userRepository;
            _departmentRepository = departmentRepository;
            _notificationService = notificationService;
            _mapper = mapper;
        }

        public async Task<DashboardStatsResponse> GetDashboardStatsAsync()
        {
            var today = DateTime.Today;
            var sevenDaysAgo = today.AddDays(-6);
            var tomorrow = today.AddDays(1);

            // 1. Lấy dữ liệu tổng quan
            var allPatients = await _patientRepository.CountAsync();
            var allDoctors = await _doctorRepository.CountAsync();

            //2. Tính toán chỉ số
            var stats = new DashboardStatsResponse
            {
                TotalPatients = allPatients,
                TotalDoctors = allDoctors,
                TodayAppointments = await _appointmentRepository.CountAsync(a => a.AppointmentDate.Date == today.Date),
                PendingAppointments = await _appointmentRepository.CountAsync(a => a.Status == AppointmentStatus.Scheduled),
            };

            //3. Dữ liệu biểu đồ 7 ngày qua
            var recentAppointments = await _appointmentRepository.FindAsync(a => a.AppointmentDate >= sevenDaysAgo && a.AppointmentDate <= tomorrow);
            var appointmentsGrouped = recentAppointments
            .GroupBy(a => a.AppointmentDate.Date)
            .ToDictionary(g => g.Key, g => g.Count());


            for (int i = 0; i < 7; i++)
            {
                var date = sevenDaysAgo.AddDays(i).Date;
                stats.AppointmentsLast7Days.Add(new ChartData
                {
                    Label = date.ToString("dd/MM"),
                    Value = appointmentsGrouped.ContainsKey(date) ? appointmentsGrouped[date] : 0
                });
            }

            //4. Dữ liệu biểu đồ theo khoa
            var appointmentDepartments = await _appointmentRepository.FindAsync(
            a => true,
            a => a.Department!);// Nhớ Include để có dữ liệu Khoa

            stats.AppointmentsByDepartment = appointmentDepartments
                .GroupBy(a => a.Department?.Name??"Chưa rõ")
                .Select(g => new ChartData
                {
                    Label = g.Key,
                    Value = g.Count()
                })
                .ToList();


            //5. Tính toán doanh thu
            // doanh thu hôm nay
            stats.TodayRevenue = await _invoiceRepository.SumAsync(i => i.InvoiceDate.Date == today.Date && i.PaymentStatus == "Paid", i => i.TotalAmount);
            // doanh thu 7 ngày qua
            stats.Last7DaysRevenue = await _invoiceRepository.SumAsync(i => i.InvoiceDate >= sevenDaysAgo && i.InvoiceDate <= tomorrow && i.PaymentStatus == "Paid", i => i.TotalAmount);
            // doanh thu tổng
            stats.TotalRevenue = await _invoiceRepository.SumAsync(i => i.PaymentStatus == "Paid", i => i.TotalAmount);

            return stats;

        }
        public async Task<bool> AssignRoleAndProfileAsync(AssignRoleRequest request)
        {
            var user = await _userRepository.GetByIdAsync(request.UserId);
            if (user == null) throw new KeyNotFoundException("Người dùng không tìm thấy!");

            // ✅ Validate trước khi thay đổi state
            if (request.NewRole == AppRoles.Doctor)
            {
                if (request.DoctorProfile == null)
                    throw new ArgumentException("Cần thông tin hồ sơ bác sĩ!");

                var existingDoctor = await _doctorRepository.GetByIdAsync(request.UserId);
                if (existingDoctor != null)
                    throw new InvalidOperationException("Đã có hồ sơ bác sĩ!");

                var department = await _departmentRepository.GetByIdAsync(request.DoctorProfile.DepartmentId);
                if (department == null)
                    throw new KeyNotFoundException("Khoa không tồn tại!");
            }

            // ✅ Chỉ thay đổi state sau khi tất cả validation pass
            user.AssignRole(request.NewRole);
            await _userRepository.UpdateAsync(user);

            if (request.NewRole == AppRoles.Doctor)
            {
                if (request.DoctorProfile == null) { throw new ArgumentException("Tạo bác sĩ mới cần thêm các thông tin hồ sơ của họ"); }
                var newDoctor = new Doctor(request.UserId, user.FullName,
                    request.DoctorProfile.DoctorCode, request.DoctorProfile.Specialty,
                    request.DoctorProfile.DepartmentId);
                await _doctorRepository.AddAsync(newDoctor);
            }
            await _notificationService.SendNotificationAsync(request.UserId,"Cấp Role", $"bạn đã được cấp role :{request.NewRole}","Authentication");
            // ✅ Save once - Atomic
            await _unitOfWork.SaveChangesAsync();

            return true;
        }



        public async Task<List<UserResponse>> GetAllUsersAsync(string searchTerm = "")
        {
            var users = await _userRepository.FindAsync(u =>
               string.IsNullOrEmpty(searchTerm) ||
               u.FullName.Contains(searchTerm) ||
               u.UserName.StartsWith(searchTerm));


            return _mapper.Map<List<UserResponse>>(users);
        }

        public async Task<List<PatientAdminResponse>> GetPatientAsync(string? searchTerm)
        {
            var patient =await _patientRepository.FindAsync(p => (string.IsNullOrEmpty(searchTerm)
          || p.FullName.Contains(searchTerm)
          || p.PhoneNumber!.Contains(searchTerm))
          && p.User != null
          && p.User.Roles=="Patient",
        p => p.Appointments,
        p =>p.User);
            var patientAdminResponse = _mapper.Map<List<PatientAdminResponse>>(patient);
            return patientAdminResponse.OrderByDescending(p => p.CreatedAt).ToList();

            //return patient.Select(p => new PatientAdminResponse
            //{
            //    PatientId = p.Id,
            //    PatientName = p.FullName,
            //    PhoneNumber = p.PhoneNumber!,
            //    TotalAppointments = p.Appointments?.Count ?? 0,
            //    IsLocked = p.User?.IsLocked ??false,
            //    CreatedAt = p.User?.CreatedAt ??DateTime.UtcNow
            //}).OrderByDescending(p => p.CreatedAt).ToList();
        }

        public async Task<bool> TooglePatientLockAsync(Guid PatientId)
        {
            var user =await _userRepository.GetByIdAsync(PatientId);
            if (user == null) throw new KeyNotFoundException($"không tìm thấy Tài khoản có Id {PatientId}");
            user.ToggleLockStatus();

            await _unitOfWork.SaveChangesAsync();
            return true;

        }
    }
}
