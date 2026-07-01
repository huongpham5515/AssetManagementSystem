using Capstone.Models;

namespace Capstone1.Repositories
{
    public interface IWorkAssignmentRepository
    {
        Task AssignUserToWorkAsync(WorkAssigned assignment);
        Task RemoveUserFromWorkAsync(WorkAssigned assignment);
        Task UpdateWorkAssignedAsync(WorkAssigned assignment);
        Task RemoveAllAssignmentsFromWorkAsync(int workId);
    }
}
