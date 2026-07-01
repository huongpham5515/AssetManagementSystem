using Capstone.Models;
using Capstone1.Models;
using Capstone1.Repositories;

namespace Capstone1.Services
{
    public class NotificationService : INotificationService
    {
        private readonly INotificationRepository _notificationRepo;
        private readonly IUserRepository _userRepo;
        private readonly IRequestReportRepository _requestReportRepo;

        public NotificationService(INotificationRepository noti, IUserRepository user, IRequestReportRepository re) {
            _notificationRepo = noti;
            _userRepo = user;
            _requestReportRepo = re;
        }
        public async Task CreateNotificationOnNewRequestAsync(RequestReportForm request)
        {
            var creator = await _userRepo.GetUserByIdAsync(request.CreatedBy);
            if (creator == null) return;

            var notifications = new List<Notification>();
            var recipients = new List<User>();

            if (request.WarehouseID != null)
            {
                if (creator.ManagerID.HasValue)
                {
                    var manager = await _userRepo.GetUserByIdAsync(creator.ManagerID.Value);
                    if (manager != null)
                    {
                        recipients.Add(manager);
                    }
                }
            }
            else
            {
                var creatorRole = creator.Role?.RoleName;
                if (creatorRole != "AssetsManager" && creatorRole != "WarehouseManager" && creatorRole != "GeneralManager")
                {
                    var allUsers = await _userRepo.GetAllUsersAsync();
                    recipients.AddRange(allUsers.Where(u => u.Role?.RoleName == "AssetsManager"));
                }
            }

            foreach (var recipient in recipients)
            {
                notifications.Add(new Notification
                {
                    UserID = recipient.UserID,
                    ActorUserId = creator.UserID,
                    Type = NotificationType.NewRequestSubmitted,
                    EntityType = "Request",
                    EntityID = request.RequestID,
                    Title = "New Request Submitted",
                    Description = $"{creator.FullName} has submitted a new request ({request.Type}) for your review.",
                    CreatedDate = DateTime.UtcNow,
                    IsRead = false
                });
            }

            if (notifications.Any())
            {
                await _notificationRepo.AddMultipleNotificationsAsync(notifications);
            }
        }

        public async Task CreateNotificationOnRequestProcessedAsync(RequestApproval approval)
        {
            var request = await _requestReportRepo.GetRequestReportFromIdAsync(approval.RequestID);
            if (request == null) return;

            var approver = await _userRepo.GetUserByIdAsync(approval.ApproveBy);
            if (approver == null) return;

            var notification = new Notification
            {
                UserID = request.CreatedBy,
                ActorUserId = approver.UserID,
                Type = approval.Status == RequestStatus.Approved ? NotificationType.RequestApproved : NotificationType.RequestRejected,
                EntityType = "Request",
                EntityID = request.RequestID,
                Title = $"Request {approval.Status}",
                Description = $"Your request ({request.Type}) has been {approval.Status} by {approver.FullName}.",
                CreatedDate = DateTime.UtcNow,
                IsRead = false
            };
            await _notificationRepo.AddNotificationAsync(notification);
        }

        public async Task CreateNotificationOnWorkAssignedAsync(Work work, int assignedUserId)
        {
            var creator = await _userRepo.GetUserByIdAsync(work.CreateBy);
            if (creator == null) return;

            var notification = new Notification
            {
                UserID = assignedUserId,
                ActorUserId = creator.UserID,
                Type = NotificationType.NewWorkAssigned,
                EntityType = "Work",
                EntityID = work.WorkID,
                Title = "New Work Assigned",
                Description = $"You have been assigned a new work: '{work.Name}' by {creator.FullName}.",
                CreatedDate = DateTime.UtcNow,
                IsRead = false
            };
            await _notificationRepo.AddNotificationAsync(notification);
        }
    }
}
