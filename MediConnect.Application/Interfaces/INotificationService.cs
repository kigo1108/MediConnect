using MediConnect.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace MediConnect.Application.Interfaces
{
    public interface INotificationService
    {
        Task SendNotificationAsync(Guid userId , string title, string message,string type);
        Task <IEnumerable<Notification>> GetMyUnReadNoticationAsync(Guid userId);
    }
}
