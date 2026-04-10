using MediConnect.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace MediConnect.Application.Interfaces
{
    public interface IScheduleService
    {
        Task<Guid> CreateScheduleAsync(CreateScheduleRequest request);

        // Bệnh nhân dùng hàm này để xem hôm nay bác sĩ có mấy ca rảnh
        Task<List<ScheduleResponse>> GetDoctorSchedulesAsync(Guid doctorId, DateTime date);
    }
}
