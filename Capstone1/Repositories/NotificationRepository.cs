using Capstone.Models;
using Microsoft.EntityFrameworkCore;

namespace Capstone1.Repositories
{
    public class NotificationRepository : INotificationRepository
    {
        private readonly APIDbContext _dbContext;

        public NotificationRepository(APIDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task AddMultipleNotificationsAsync(List<Notification> notifications)
        {
            await _dbContext.Notifications.AddRangeAsync(notifications);
            await _dbContext.SaveChangesAsync();
        }

        public async Task AddNotificationAsync(Notification notification)
        {
            await _dbContext.Notifications.AddAsync(notification);
            await _dbContext.SaveChangesAsync();
        }

        public async Task<List<Notification>> GetNotificationsForUserAsync(int userId)
        {
            return await _dbContext.Notifications
                  .Where(n => n.UserID == userId)
                  .OrderByDescending(n => n.CreatedDate)
                  .ToListAsync();
        }
    }
}
