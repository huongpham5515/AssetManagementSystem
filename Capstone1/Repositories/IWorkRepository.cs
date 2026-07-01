using Capstone.Models;

namespace Capstone1.Repositories
{
    public interface IWorkRepository
    {
        Task AddWorkAsync(Work work);
        Task UpdateWorkAsync(Work work);
        Task<Work> GetWorkByIdAsync(int id);
        Task<List<Work>> GetWorksCreatedByManagerAsync(int userId);
        Task<List<Work>> GetAllWorksCreatedAsync();
        Task<List<int>> GetWorkIdsAssignedToStaff(int userId);

        Task<List<Work>> GetListWorkAssigned(int userId);

        Task<List<WorkAssigned>> GetWorkAssignmentsAsync(int workID);
        Task DeleteWorkAsync(Work work);
        Task<List<Work>> GetWorksAssignedToUserAsync(int userId);
        Task SaveChangeAsync();
        Task<Work> GetAssignedWorkByIdForUserAsync(int workId, int userId);
    }

}
