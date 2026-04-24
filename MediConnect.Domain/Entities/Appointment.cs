using System;
using System.Collections.Generic;
using System.Text;

namespace MediConnect.Domain.Entities
{
    public class Appointment
    {
        public Guid Id { get; private set;  }
        public Guid PatientId { get; private set; }
        public Guid? DoctorId { get; private set; }
        public Guid DepartmentId { get; private set; }
        public DateTime AppointmentDate { get; private set; }
        public int? QueueNumber { get; private set; }
        public AppointmentStatus Status { get; private set; }

        public virtual Patient? Patient { get; set; }
        public virtual Department? Department { get; set; }
        public virtual Doctor? Doctor { get; set; }
        public virtual MedicalRecord? MedicalRecord { get; set; }

        public Guid ScheduleId { get; private set; }
        public virtual DoctorSchedule? Schedule { get; set; }

        private Appointment() { }
        public Appointment(Guid patientId, Guid departmentId, Guid? doctorId, Guid scheduleId, DateTime appointmentDate)
        {
            if (patientId == Guid.Empty) throw new ArgumentException("PatientId không hợp lệ.");
            if (departmentId == Guid.Empty) throw new ArgumentException("DepartmentId không hợp lệ.");
            if (scheduleId == Guid.Empty) throw new ArgumentException("ScheduleId không hợp lệ.");
            if (appointmentDate < DateTime.Now) throw new ArgumentException("không thể đặt lịch ở quá khứ");
            Id = Guid.NewGuid();
            PatientId = patientId;
            DepartmentId = departmentId;
            DoctorId = doctorId;
            ScheduleId = scheduleId;
            AppointmentDate = appointmentDate;
            Status = AppointmentStatus.Scheduled;
            QueueNumber = null;
        }
        public void CheckIn(int queueNumber)
        {
            if (Status != AppointmentStatus.Scheduled) throw new InvalidOperationException("lịch khám này chưa đặt lịch trước");
            QueueNumber = queueNumber;
            Status = AppointmentStatus.CheckedIn;
        }
        public void StartConsultation()
        {
            if (Status != AppointmentStatus.CheckedIn) throw new InvalidOperationException("lịch khám này chưa được check in");
            Status = AppointmentStatus.InProgress;
        }
        public void Cancel()
        {
            if (Status == AppointmentStatus.CheckedIn || Status == AppointmentStatus.Scheduled)
            {
                Status = AppointmentStatus.Canceled;
            }
            else 
            {
                throw new InvalidOperationException("bạn không thể hủy cuộc hẹn đang được tiến hành");
            }
        }
        public void Complete()
        {
            if (Status != AppointmentStatus.InProgress) throw new InvalidOperationException("lịch khám này chưa được bắt đầu");
            Status = AppointmentStatus.Completed;
        }

        public void Reschedule(DateTime newDate, Guid newScheduleId)
        {
            if (Status != AppointmentStatus.Scheduled)
                throw new InvalidOperationException("Chỉ được đổi lịch khi hệ thống đang ở trạng thái 'Đã đặt' (Chưa Check-in)!");

            if (newDate < DateTime.UtcNow)
                throw new ArgumentException("Không thể đổi lịch sang ngày trong quá khứ!");

            AppointmentDate = newDate;
            ScheduleId = newScheduleId;
        }
    }
}
