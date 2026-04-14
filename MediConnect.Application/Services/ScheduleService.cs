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
        private readonly IUnitOfWork _unitOfWork;

        public ScheduleService(
            IGenericRepository<DoctorSchedule> scheduleRepository,
            IGenericRepository<Doctor> doctorRepository,
            IUnitOfWork unitOfWork)
        {
            _scheduleRepository = scheduleRepository;
            _doctorRepository = doctorRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Guid> CreateScheduleAsync(CreateScheduleRequest request)
        {
            var doctor = await _doctorRepository.GetByIdAsync(request.DoctorId);
            if (doctor == null) throw new KeyNotFoundException("không tìm thấy Bác sĩ này trong hệ thống");
            // 2. THUẬT TOÁN CHỐNG TRÙNG GIỜ (Overlapping Time Algorithm)
            // Lấy tất cả các ca của bác sĩ này trong CÙNG NGÀY hôm đó
            var existingSchedules = await _scheduleRepository.FindAsync(
                s => s.DoctorId == request.DoctorId && s.ScheduleDate == request.ScheduleDate.Date);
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
            return newSchedule.DoctorId;
        }

        public async Task<List<ScheduleResponse>> GetDoctorSchedulesAsync(Guid doctorId, DateTime date)
        {
            var schedules = await _scheduleRepository.FindAsync(
                s=> s.DoctorId == doctorId &&s.ScheduleDate == date.Date,
                s=> s.Doctor);

            if (!schedules.Any())
            {
                throw new KeyNotFoundException("Không tìm thấy lịch làm việc nào cho bác sĩ này vào ngày đã chọn !");
            }
            return schedules
                .OrderBy(s =>s.StartTime)
                .Select(s => new ScheduleResponse
                {
                    Id = s.Id,
                    DoctorId = s.DoctorId,
                    DoctorName = s.Doctor != null ? s.Doctor.FullName : "N?A",
                    ScheduleDate = s.ScheduleDate,
                    StartTime = s.StartTime,
                    EndTime = s.EndTime,
                    MaxAppointments = s.MaxAppointments
                }).ToList();
        }
    }
}
