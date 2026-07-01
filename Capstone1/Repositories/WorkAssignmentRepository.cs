using Capstone.Models;
using Microsoft.EntityFrameworkCore;

namespace Capstone1.Repositories
{
    public class WorkAssignmentRepository : IWorkAssignmentRepository
    {
        private readonly APIDbContext _dbContext;

        public WorkAssignmentRepository(APIDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task AssignUserToWorkAsync(WorkAssigned assignment)
        {
            _dbContext.WorkAssigneds.Add(assignment);
            await _dbContext.SaveChangesAsync();
        }

        public async Task RemoveUserFromWorkAsync(WorkAssigned assignment)
        {
            _dbContext.WorkAssigneds.Remove(assignment);
            await _dbContext.SaveChangesAsync();
        }

        public async Task UpdateWorkAssignedAsync(WorkAssigned assignment)
        {
           _dbContext.WorkAssigneds.Update(assignment);
            await _dbContext.SaveChangesAsync();
        }

        public async Task RemoveAllAssignmentsFromWorkAsync(int workId)
        {
            var assignments = await _dbContext.WorkAssigneds
                .Where(a => a.WorkID == workId)
                .ToListAsync();

            if (assignments.Any())
            {
                _dbContext.WorkAssigneds.RemoveRange(assignments);
            }
            await _dbContext.SaveChangesAsync();
        }
    }
}
