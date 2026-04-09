using System;
using System.Collections.Generic;
using System.Reflection.Emit;
using System.Text;

namespace MediConnect.Domain.Entities
{
    public class Doctor
    {
        public Guid Id { get; private set; }
        public string FullName { get; private set; }
        public string Specialty { get; private set; }
        public Guid DepartmentId { get; private set; }

        private Doctor() { }
        public Doctor(string name, string specialty, Guid departmentId) 
        {
            Id = Guid.NewGuid();
            if(string.IsNullOrEmpty(name)) throw new ArgumentException("Tên bác sĩ không được để trống");
            if (string.IsNullOrEmpty(specialty)) throw new ArgumentException("Tên chuyên khoa không được để trống");
            if (departmentId == Guid.Empty) throw new ArgumentException("DepartmentId không hợp lệ.");
            FullName = name;
            Specialty = specialty;
            DepartmentId = departmentId;
        }
    }
}
