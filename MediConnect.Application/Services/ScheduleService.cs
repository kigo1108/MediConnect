using MediConnect.Application.DTOs.Request;
using MediConnect.Application.DTOs.Response;
using MediConnect.Application.Interfaces;
using MediConnect.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Reflection.Emit;
using System.Text;

namespace MediConnect.Application.Services
{
    public class ScheduleService : IScheduleService
    {
        private readonly IGenericRepository<DoctorSchedule> _scheduleRepository;
        private readonly IGenericRepository<Doctor> _doctorRepository;
        private readonly IGenericRepository<Appointment> _appointmentsRepository;
        private readonly INotificationService _notificationService;
        private readonly IUnitOfWork _unitOfWork;

        public ScheduleService(
            IGenericRepository<DoctorSchedule> scheduleRepository,
            IGenericRepository<Doctor> doctorRepository,
            IGenericRepository<Appointment> appointmentsRepository,
            IUnitOfWork unitOfWork,
            INotificationService notificationService)
        {
            _scheduleRepository = scheduleRepository;
            _doctorRepository = doctorRepository;
            _appointmentsRepository = appointmentsRepository;
            _notificationService = notificationService;
            _unitOfWork = unitOfWork;
        }

        public async Task<bool> CancelScheduleAsync(Guid scheduleId)
        {
            var schedule =await _scheduleRepository.GetByIdAsync(scheduleId);
            if (schedule == null) throw new KeyNotFoundException("Không tìm thấy lịch làm việc này trong hệ thống !");
            schedule.CancelSchedule();

            var appointments = await _appointmentsRepository.FindAsync(a => a.ScheduleId == scheduleId);
            foreach (var appointment in appointments)
            {
                appointment.Cancel();
                await _appointmentsRepository.UpdateAsync(appointment);
            }
            await _scheduleRepository.UpdateAsync(schedule);
            await _unitOfWork.SaveChangesAsync();
            await _notificationService.SendNotificationAsync(schedule.DoctorId, "Lịch Làm Việc", $"Bạn vừa được Admin hủy ca làm việc  vào ngày {schedule.ScheduleDate.Date} có thời gian Từ {schedule.StartTime} Đến {schedule.EndTime}",
                "Schedule");
            return true;

        }

        public async Task<Guid> CreateScheduleAsync(CreateScheduleRequest request)
        {
            var doctor = await _doctorRepository.GetByIdAsync(request.DoctorId);
            if (doctor == null) throw new KeyNotFoundException("không tìm thấy Bác sĩ này trong hệ thống");
            // 2. THUẬT TOÁN CHỐNG TRÙNG GIỜ (Overlapping Time Algorithm)
            // Lấy tất cả các ca của bác sĩ này trong CÙNG NGÀY hôm đó
            var existingSchedules = await _scheduleRepository.FindAsync(
                s => s.DoctorId == request.DoctorId && s.ScheduleDate == request.ScheduleDate.Date && !s.IsCancelled);
            bool isOverLapping = existingSchedules.Any(s =>request.StartTime < s.EndTime && request.EndTime>s.StartTime);
            if (isOverLapping)
            {
                throw new InvalidOperationException("Ca làm việc này bị trùng lặp với 1 ca khác của bác sĩ !");

            }
            var newSchedule = new DoctorSchedule(
                request.DoctorId,
                request.ScheduleDate,
                request.StartTime,
                request.EndTime,
                request.MaxAppointments
                );
            await _scheduleRepository.AddAsync( newSchedule );
            await _unitOfWork.SaveChangesAsync();
            await _notificationService.SendNotificationAsync(request.DoctorId, "Lịch Làm Việc", $"Bạn vừa được Admin xếp ca làm việc mới vào ngày {request.ScheduleDate.Date} Từ {request.StartTime} Đến {request.EndTime}",
                "Schedule");
            return newSchedule.DoctorId;
        }

        public async Task<ScheduleResponse> UpdateScheduleAsync(Guid ScheduleId, UpdateScheduleRequest request)
        {
            var schedule =await _scheduleRepository.GetByIdAsync(ScheduleId);
            if (schedule == null) throw new KeyNotFoundException("Không tìm thấy lịch làm việc này trong hệ thống !");
            schedule.UpdateSchedule(request.StartTime, request.EndTime, request.MaxAppointments);
            await _unitOfWork.SaveChangesAsync();
            await _notificationService.SendNotificationAsync(schedule.DoctorId, "Lịch Làm Việc", $"Bạn vừa được Admin cập nhật ca giờ việc mới chuyển từ {schedule.StartTime} đến" +
                $"{schedule.EndTime} ngày {schedule.ScheduleDate.Date} sang thành từ {request.StartTime} đến {request.EndTime} ngày {schedule.ScheduleDate.Date}", "Schedule");
            return new ScheduleResponse
            {
                Id = schedule.Id,
                DoctorId = schedule.DoctorId,
                DoctorName = (await _doctorRepository.GetByIdAsync(schedule.DoctorId))?.FullName ?? "N/A",
                ScheduleDate = schedule.ScheduleDate,
                StartTime = schedule.StartTime,
                EndTime = schedule.EndTime,
                MaxAppointments = schedule.MaxAppointments
            };
        }

        public async Task<List<ScheduleResponse>> GetDoctorSchedulesAsync(Guid doctorId, DateTime date, bool includeCancelled = false)
        {
            var schedules = await _scheduleRepository.FindAsync(
                s => s.DoctorId == doctorId && s.ScheduleDate == date.Date,
                s => s.Doctor);

            if (!schedules.Any())
            {
                throw new KeyNotFoundException("Không tìm thấy lịch làm việc nào cho bác sĩ này vào ngày đã chọn !");
            }

            // Lọc bỏ các lịch đã hủy nếu includeCancelled = false
            var filteredSchedules = schedules.AsEnumerable();
            if (!includeCancelled)
            {
                filteredSchedules = filteredSchedules.Where(s => !s.IsCancelled);
            }

            return filteredSchedules
                .OrderBy(s => s.StartTime)
                .Select(s => new ScheduleResponse
                {
                    Id = s.Id,
                    DoctorId = s.DoctorId,
                    DoctorName = s.Doctor != null ? s.Doctor.FullName : "N/A",
                    ScheduleDate = s.ScheduleDate,
                    StartTime = s.StartTime,
                    EndTime = s.EndTime,
                    MaxAppointments = s.MaxAppointments,
                    IsCancelled = s.IsCancelled
                }).ToList();
        }
    }
}
