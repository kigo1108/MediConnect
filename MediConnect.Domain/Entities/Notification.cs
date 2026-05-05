using System;
using System.Collections.Generic;
using System.Text;

namespace MediConnect.Domain.Entities
{
    public class Notification
    {
        public Guid Id { get; private set; }
        public Guid UserId { get; private set; }
        public string Title { get; private set; } = null!;
        public string Message { get; private set; } = null!;
        public bool IsRead { get; private set; } = false;
        public  DateTime CreatedAt { get; private set; }= DateTime.Now;
        public string Type { get; private set; } = "System";

        private Notification() { }

        public Notification(Guid userId, string title, string message, string type = "System")
        {
            Id = Guid.NewGuid();
            UserId = userId;
            Title = title;
            Message = message;
            Type = type;
            CreatedAt = DateTime.Now;
            IsRead = false;
        }

        public void MarkRead()
        {
            IsRead = true;
        }

    }
}
