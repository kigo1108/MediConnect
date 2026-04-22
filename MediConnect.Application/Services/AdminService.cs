using MediConnect.Application.DTOs.Response;
using MediConnect.Application.Interfaces;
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
        private readonly IUnitOfWork _unitOfWork;
        public AdminService(IGenericRepository<Patient> patientRepository, IGenericRepository<Appointment> appointmentRepository, IGenericRepository<Doctor> doctorRepository,
            IUnitOfWork unitOfWork, IGenericRepository<Invoice> invoiceRepository)
        {
            _patientRepository = patientRepository;
            _appointmentRepository = appointmentRepository;
            _doctorRepository = doctorRepository;
            _invoiceRepository = invoiceRepository;
            _unitOfWork = unitOfWork;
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
            a => a.Department);// Nhớ Include để có dữ liệu Khoa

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
    }
}
