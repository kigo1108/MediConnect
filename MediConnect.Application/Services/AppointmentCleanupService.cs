using MediConnect.Application.Interfaces;
using MediConnect.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace MediConnect.Application.Services
{
    public class AppointmentCleanupService : IAppointmentCleanupService
    {
        private readonly IGenericRepository<Appointment> _appointmentRepository;
        private readonly IGenericRepository<DoctorSchedule> _doctorScheduleRepository;
        private readonly IUnitOfWork _unitOfWork;

        public AppointmentCleanupService(IGenericRepository<Appointment> appointmentRepository, IGenericRepository<DoctorSchedule> doctorScheduleRepository, IUnitOfWork unitOfWork)
        {
            _appointmentRepository = appointmentRepository;
            _doctorScheduleRepository = doctorScheduleRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task CleanupPendingAppointmentsAsync()
        {
            var vietnamTime = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, TimeZoneInfo.FindSystemTimeZoneById("SE Asia Standard Time"));
            var tomorrow = vietnamTime.Date.AddDays(1);

            int targetStatus = (int)AppointmentStatus.Scheduled;
            //tìm lịch hẹn của ngày hôm nay
            var pendingAppointments = await _appointmentRepository.FindAsync(a => a.AppointmentDate < tomorrow && (int)a.Status == targetStatus);
            if (!pendingAppointments.Any()) return;
            foreach (var appointment in pendingAppointments)
            {
                appointment.Cancel();
                await _appointmentRepository.UpdateAsync(appointment);
            }
            await _unitOfWork.SaveChangesAsync();
        }

            


    }
}
