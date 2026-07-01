using Capstone.Models;

namespace Capstone1.Repositories
{
    public interface IRequestApprovalRepository
    {
        Task AddApprovalAsync(RequestApproval approval);
    }
}
