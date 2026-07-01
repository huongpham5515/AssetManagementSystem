using Capstone.Models;

namespace Capstone1.Services
{
    public interface INotificationService
    {
        Task CreateNotificationOnNewRequestAsync(RequestReportForm request);
        Task CreateNotificationOnRequestProcessedAsync(RequestApproval approval);
        Task CreateNotificationOnWorkAssignedAsync(Work work, int assignedUserId);
    }
}
