using MediConnect.Application.Hubs;
using MediConnect.Application.Interfaces;
using MediConnect.Domain.Entities;
using Microsoft.AspNetCore.SignalR;
namespace MediConnect.Application.Services
{
    public class NotificationService : INotificationService
    {
        private readonly IGenericRepository<Notification> _notificationRepository;
        private readonly IHubContext<NotificationHub>  _hubcontext;
        private readonly IUnitOfWork _unitOfWork;
        public NotificationService(
            IGenericRepository<Notification> notificationRepository,
            IHubContext<NotificationHub> hubContext,
            IUnitOfWork unitOfWork)
        {
            _notificationRepository = notificationRepository;
            _hubcontext = hubContext;
            _unitOfWork = unitOfWork;
        }

        public async Task<List<Notification>> GetMyNotificationsAsync(Guid id)
        {
            var notifications= await _notificationRepository.FindAsync(d => d.UserId == id);
            return notifications.OrderByDescending(n => n.CreatedAt).ToList();
        }

        public async Task<bool> MarkAsReadAsync(Guid notificationId)
        {
            var notification = await _notificationRepository.GetByIdAsync(notificationId);
            if (notification == null) return false;
            notification.MarkRead();
            await _notificationRepository.UpdateAsync(notification);
            await _unitOfWork.SaveChangesAsync();
            return true;
        }

        public async Task SendNotificationAsync(Guid userId, string title, string message, string type)
        {
            var notif = new Notification(userId, title, message, type);
            await _notificationRepository.AddAsync(notif);
            await _unitOfWork.SaveChangesAsync();

            // phát thông báo cho User
            await _hubcontext.Clients.User(userId.ToString()).SendAsync("ReceiveNotification", new
            {
                Id= notif.Id,
                Title =notif.Title,
                Message =notif.Message,
                Type = notif.Type,
                createAt= notif.CreatedAt
            });
        }
    }
}
