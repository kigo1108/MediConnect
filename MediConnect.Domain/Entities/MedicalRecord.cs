using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;

namespace MediConnect.Domain.Entities
{
    public class MedicalRecord
    {
        public Guid Id { get; private set; }
        public Guid AppointmentId { get; private set; }
        public string? Symptoms { get; private set; }
        public string? Diagnosis { get; private set; }
        public string? Prescription {  get; private set; }
        public DateTime CreatedAt { get; private set; }
        public RecordStatus Status { get; private set; }

        public virtual Appointment Appointment { get; private set; }
        private MedicalRecord() { }

        public MedicalRecord(Guid appointmentId, string? symptoms, string? diagnosis, string? prescription)
        {
            if (appointmentId == Guid.Empty) throw new ArgumentException("PatientId không hợp lệ.");
            Id =Guid.NewGuid();
            Symptoms = symptoms;
            AppointmentId = appointmentId;
            Prescription = prescription;
            Diagnosis=diagnosis;
            CreatedAt = DateTime.UtcNow;
            Status = RecordStatus.Draft;
        }


        public void UpdateDiagnosis(string? diagnosis, string? prescription)
        {
            if (Status == RecordStatus.Completed)
            {
                throw new Exception("Không thể sửa bệnh án đã khóa");
            }
            Diagnosis = diagnosis;
            Prescription = prescription;
        }   

        public void LockRecord()
        {
            Status = RecordStatus.Completed;
        }
    }

}
