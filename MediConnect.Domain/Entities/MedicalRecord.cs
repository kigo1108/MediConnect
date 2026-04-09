using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;

namespace MediConnect.Domain.Entities
{
    public class MedicalRecord
    {
        public Guid Id { get; private set; }
        public Guid PatientId {  get; private set; }
        public Guid DoctorId { get; private set; }
        public Guid DepartmentId { get; private set; }
        public string? Diagnosis { get; private set; }
        public string? Prescription {  get; private set; }
        public DateTime CreatedAt { get; private set; }
        public RecordStatus Status { get; private set; }

        private MedicalRecord() { }

        public MedicalRecord(Guid patientId, Guid doctorId, Guid departmentId,string diagnosis)
        {
            if (patientId == Guid.Empty) throw new ArgumentException("PatientId không hợp lệ.");
            if (doctorId == Guid.Empty) throw new ArgumentException("DoctorId không hợp lệ.");
            if (departmentId == Guid.Empty) throw new ArgumentException("DepartmentId không hợp lệ.");
            Id =Guid.NewGuid();
            PatientId=patientId;
            DoctorId=doctorId;
            DepartmentId=departmentId;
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
