using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Reflection.Emit;
using System.Text;

namespace MediConnect.Domain.Entities
{
    public class Doctor
    {
        public Guid Id { get; private set; }
        public string DoctorId { get; private set; } = null!;
        public string FullName { get; private set; } = null!;
        public string Specialty { get; private set; } = null!;
        public Guid? DepartmentId { get; private set; }

        public string PhoneNumber { get; private set; } = string.Empty;
        public string? Avatar { get; private set; }
        public string? Biography { get; private set; }
        public virtual Department Department { get; private set; }

        [ForeignKey("Id")]
        public virtual User User { get; private set; }
        private Doctor() { }
        public Doctor(Guid id, string name,string doctorId, string specialty, Guid departmentId) 
        {
            
            if (string.IsNullOrEmpty(doctorId)) throw new ArgumentException("doctor code không được để trống");
            if (string.IsNullOrEmpty(name)) throw new ArgumentException("Tên bác sĩ không được để trống");
            if (string.IsNullOrEmpty(specialty)) throw new ArgumentException("Tên chuyên khoa không được để trống");
            if (departmentId == Guid.Empty) throw new ArgumentException("DepartmentId không hợp lệ.");
            Id = id;
            FullName = name;
            DoctorId = doctorId;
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

        public void UpdateProfile(string phoneNumber, string? avatar, string? biography)
        {
            if (string.IsNullOrEmpty(phoneNumber)) throw new ArgumentException("Số điện thoại không được để trống");
            PhoneNumber = phoneNumber;
            Avatar = avatar;
            Biography = biography;
        }
    }
}
