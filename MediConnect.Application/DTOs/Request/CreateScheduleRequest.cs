using System;
using System.Collections.Generic;
using System.Text;

namespace MediConnect.Application.DTOs.Request
{
    public class CreateScheduleRequest
    {
        public Guid DoctorId { get; set; }
        public DateTime ScheduleDate { get; set; }

        // Frontend sẽ gửi lên chuỗi "08:00:00" -> C# sẽ tự động map thành TimeSpan
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }

        public int MaxAppointments { get; set; } // VD: 20 người/ca
    }
}
