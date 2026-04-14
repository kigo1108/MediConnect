using System;
using System.Collections.Generic;
using System.Reflection.Emit;
using System.Text;

namespace MediConnect.Domain.Entities
{
    public class Doctor
    {
        public Guid Id { get; private set; }
        public string DoctoId { get; private set; }
        public string FullName { get; private set; }
        public string Specialty { get; private set; }
        public Guid DepartmentId { get; private set; }
        public virtual Department Department { get; set; }
        private Doctor() { }
        public Doctor(Guid id, string name,string doctorId, string specialty, Guid departmentId) 
        {
            
            if (string.IsNullOrEmpty(doctorId)) throw new ArgumentException("doctor code không được để trống");
            if (string.IsNullOrEmpty(name)) throw new ArgumentException("Tên bác sĩ không được để trống");
            if (string.IsNullOrEmpty(specialty)) throw new ArgumentException("Tên chuyên khoa không được để trống");
            if (departmentId == Guid.Empty) throw new ArgumentException("DepartmentId không hợp lệ.");
            Id = id;
            FullName = name;
            DoctoId = doctorId;
            Specialty = specialty;
            DepartmentId = departmentId;
        }
        public void Update( string specialty, Guid departmentId)
        {
            if (string.IsNullOrEmpty(specialty)) throw new ArgumentException("Tên chuyên khoa không được để trống");
            if (departmentId == Guid.Empty) throw new ArgumentException("DepartmentId không hợp lệ.");
            Specialty = specialty;
            DepartmentId = departmentId;
        }
    }
}
