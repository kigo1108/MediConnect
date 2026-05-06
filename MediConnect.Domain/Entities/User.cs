using MediConnect.Domain.Constants;
using System;
using System.Collections.Generic;
using System.Reflection.Emit;
using System.Security.Cryptography;
using System.Text;
using System.Xml.Linq;

namespace MediConnect.Domain.Entities
{
    public class User
    {
        public  Guid Id { get; private set; }
        public string UserName { get; private set; } = string.Empty;
        public string FullName { get; private set; } = string.Empty;
        public string Email { get; private set; } = string.Empty;
        public string PasswordHash { get; private set; } = string.Empty;
        public string Roles { get; private set; } = string.Empty;
        public DateTime CreatedAt { get; private set; }
        public bool IsLocked { get; private set; } = false;
        public bool IsEmailConfirmed { get; private set; } = false;

        public User() { }

        public User(string username ,string name,string passwordHash,string roles,string email)
        {
            Id= Guid.NewGuid();
            if(username.Length <5 || username.Length>12) throw new ArgumentException("Tên tài khoản phải nằm trong khoảng 5 - 12 ký tự");
            UserName= username;
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException("Họ và tên không được để trống");

            }
            FullName= name;
            PasswordHash = passwordHash;
            Roles = roles;
            CreatedAt = DateTime.UtcNow;
            Email = email;
        }
        public void AssignRole (string roles)
        {
            Roles = roles;
        }
        public void ToggleLockStatus()
        {
            IsLocked = !IsLocked;
        }
        public void ConfirmEmail()
        {
            IsEmailConfirmed = true;
        }
    }
}
