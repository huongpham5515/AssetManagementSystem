using Capstone.Models;

namespace Capstone1.Repositories
{
    public interface IRequestReportRepository
    {
        Task AddRequestReportAsync(RequestReportForm request);
        Task RemoveRequestReportAsync(RequestReportForm request);
        Task UpdateRequestReportAsync(RequestReportForm request);
        Task<RequestReportForm> GetRequestReportFromIdAsync(int id);
        Task<List<RequestReportForm>> GetListReportRequestAsync();
        Task<List<RequestReportForm>> GetListReportRequestForRequestorAsync(int id);
        Task<List<RequestReportForm>> GetListRequestforManager(int userId, string role); 
        Task<List<int>> GetStaffManageByManagerId(int userId);

    }
}
