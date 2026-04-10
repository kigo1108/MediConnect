using System;
using System.Collections.Generic;
using System.Text;

namespace MediConnect.Domain.Entities
{
    public class DoctorSchedule
    {
        public Guid Id { get; private set; }
        public Guid DoctorId { get; private set; }
        public DateTime ScheduleDate {  get; private set; }
        public TimeSpan StartTime { get; private set; }
        public TimeSpan EndTime { get; private set; }
        public int MaxAppointments { get; private set; }
        public virtual Doctor Doctor { get; private set; }
        public DoctorSchedule() { }

        public DoctorSchedule(Guid doctorId, DateTime scheduleDate, TimeSpan startTime, TimeSpan endTime, int maxAppointments)
        {
            if (startTime >= endTime)
                throw new ArgumentException("Giờ bắt đầu phải trước giờ kết thúc!");
            if (maxAppointments <= 0)
                throw new ArgumentException("Số lượng bệnh nhân tối đa phải lớn hơn 0");
            Id = Guid.NewGuid();
            DoctorId = doctorId;
            ScheduleDate = scheduleDate.Date;
            StartTime = startTime;
            EndTime = endTime;
            MaxAppointments = maxAppointments;
        }
    }
}
