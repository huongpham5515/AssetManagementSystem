using Capstone.Models;

namespace Capstone1.Repositories
{
    public interface INotificationRepository
    {
        Task AddNotificationAsync(Notification notification);
        Task<List<Notification>> GetNotificationsForUserAsync(int userId);
        Task AddMultipleNotificationsAsync(List<Notification> notifications);
    }
}
