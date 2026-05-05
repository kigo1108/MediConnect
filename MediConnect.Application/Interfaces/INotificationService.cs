using MediConnect.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace MediConnect.Application.Interfaces
{
    public interface INotificationService
    {
        Task SendNotificationAsync(Guid userId , string title, string message,string type);
        Task<List<Notification>> GetMyNotificationsAsync(Guid userId);
        Task<bool> MarkAsReadAsync(Guid notificationId);
    }
}
