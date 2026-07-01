using Capstone.Models;
using Microsoft.EntityFrameworkCore;

namespace Capstone1.Repositories
{
    public class WorkRepository : IWorkRepository
    {
        private readonly APIDbContext _dbContext;

        public WorkRepository(APIDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task AddWorkAsync(Work work)
        {
           _dbContext.Works.Add(work);
           await _dbContext.SaveChangesAsync();
        }

        public async Task<List<Work>> GetAllWorksCreatedAsync()
        {
            return await _dbContext.Works.ToListAsync();
        }


        public async Task<List<int>> GetWorkIdsAssignedToStaff(int userId)
        {
            return await _dbContext.WorkAssigneds
                    .Where(wa => wa.UserID == userId)
                    .Select(wa => wa.WorkID)
                    .ToListAsync();
        }

        public async Task<Work> GetWorkByIdAsync(int id)
        {
            return await _dbContext.Works
                         .Include(w => w.Assignments)
                         .FirstOrDefaultAsync(w => w.WorkID == id);
        }

        public async Task<List<Work>> GetWorksCreatedByManagerAsync(int userId)
        {
            return await _dbContext.Works.Where(r => r.CreateBy == userId).ToListAsync();
        }

        public async Task UpdateWorkAsync(Work work)
        {
             _dbContext.Works.Update(work);
            await _dbContext.SaveChangesAsync();
        }

        public async Task<List<Work>> GetListWorkAssigned(int userId)
        {
            var listId = await GetWorkIdsAssignedToStaff(userId);
            return await _dbContext.Works
                          .Where(r => listId.Contains(r.WorkID)).ToListAsync();
        }

        public async Task<List<WorkAssigned>> GetWorkAssignmentsAsync(int workID)
        {
            return await _dbContext.WorkAssigneds
                     .Where(wa => wa.WorkID == workID)
                     .ToListAsync();
        }

        public async Task DeleteWorkAsync(Work work)
        {
            _dbContext.Works.Remove(work);  
            await _dbContext.SaveChangesAsync();
        }

        public async Task SaveChangeAsync()
        {
            await _dbContext.SaveChangesAsync();
        }

        public async Task<List<Work>> GetWorksAssignedToUserAsync(int userId)
        {
            return await _dbContext.WorkAssigneds
                    .Where(wa => wa.UserID == userId)
                    .Select(wa => wa.Work)
                    .ToListAsync();
        }

        public async Task<Work> GetAssignedWorkByIdForUserAsync(int workId, int userId)
        {
            var work = await _dbContext.Works
                .Include(w => w.Assignments)
                .FirstOrDefaultAsync(w => w.WorkID == workId && w.Assignments.Any(a => a.UserID == userId));

            return work;
        }

    }
}
