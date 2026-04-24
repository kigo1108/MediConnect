using System;
using System.Collections.Generic;
using System.Reflection.Emit;
using System.Runtime.InteropServices;
using System.Text;

namespace MediConnect.Domain.Entities
{
    public class MedicalRecord
    {
        public Guid Id { get; private set; }
        public Guid AppointmentId { get; private set; }
        public string? DoctorName { get; private set; }
        public string? Symptoms { get; private set; }
        public string? Diagnosis { get; private set; }
        public DateTime CreatedAt { get; private set; }
        public RecordStatus Status { get; private set; }
        public virtual ICollection<PrescriptionDetail> PrescriptionDetails { get; private set; } = new List<PrescriptionDetail>();
        public virtual ICollection<MedicalRecordAttachment> RecordAttachment { get; private set; } = new List<MedicalRecordAttachment>();
        public virtual Appointment Appointment { get; private set; } = null!;
        private MedicalRecord() { }

        public MedicalRecord(Guid appointmentId,string doctorname, string? symptoms, string? diagnosis)
        {
            if (appointmentId == Guid.Empty) throw new ArgumentException("PatientId không hợp lệ.");
            if (string.IsNullOrEmpty(doctorname)) throw new ArgumentException("Tên bác sĩ không được để trống");
            Id =Guid.NewGuid();
            DoctorName=doctorname;
            Symptoms = symptoms;
            AppointmentId = appointmentId;
            Diagnosis=diagnosis;
            CreatedAt = DateTime.UtcNow;
            Status = RecordStatus.Draft;
        }


        public void UpdateDiagnosis(string? doctorName, string? diagnosis, string? prescription)
        {
            if (Status == RecordStatus.Completed)
            {
                throw new Exception("Không thể sửa bệnh án đã khóa");
            }
            if (string.IsNullOrEmpty(doctorName)) throw new ArgumentException("Tên bác sĩ không được để trống");
            DoctorName = doctorName;
            Diagnosis = diagnosis;
        }   

        public void LockRecord()
        {
            Status = RecordStatus.Completed;
        }
    }

    
}
