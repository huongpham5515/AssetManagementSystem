using Capstone.Models;

namespace Capstone1.Repositories
{
    public class RequestApprovalRepository : IRequestApprovalRepository
    {
        private readonly APIDbContext _dbContext;
        public RequestApprovalRepository(APIDbContext dbContext) { 
            _dbContext = dbContext; 
        }
        public async Task AddApprovalAsync(RequestApproval approval)
        {
            await _dbContext.RequestApprovals.AddAsync(approval);
        }
    }
}
