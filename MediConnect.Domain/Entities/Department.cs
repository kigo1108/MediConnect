using System;
using System.Collections.Generic;
using System.Reflection.Emit;
using System.Text;

namespace MediConnect.Domain.Entities
{
    public class Department
    {
        public Guid Id { get;private set; }
        public string Name { get; private set; } = null!;
        public string Description { get; private set; } =null!;
        public bool IsDeleted { get; private set; } = false;
        private Department() { }
        public Department(String name, string description)
        {
            if(string.IsNullOrEmpty(name)) throw new ArgumentException("Tên Khoa không được để trống");
            Id = Guid.NewGuid();
            Name = name;
            Description = description;
        }
        public void Update(string name, string description)
        {
            if (string.IsNullOrEmpty(name)) throw new ArgumentException("Tên Khoa không được để trống");
            Name = name;
            Description = description;
        }
        public void SoftDelete()
        {
            IsDeleted = true;
        }
        public void Restore()
        {
            IsDeleted = false;
        }

    }
}
