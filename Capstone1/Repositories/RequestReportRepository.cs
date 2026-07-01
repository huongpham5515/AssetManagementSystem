using Capstone.Models;
using Microsoft.EntityFrameworkCore;

namespace Capstone1.Repositories
{
    public class RequestReportRepository : IRequestReportRepository
    {
        private readonly APIDbContext _dbContext;

        public RequestReportRepository(APIDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task AddRequestReportAsync(RequestReportForm request)
        {
            await _dbContext.RequestReportForms.AddAsync(request);
            await _dbContext.SaveChangesAsync();
        }


        public async Task<List<RequestReportForm>> GetListReportRequestAsync()
        {
            return await _dbContext.RequestReportForms.Include(r => r.Creator)
                .Include(r => r.Asset)
                .ToListAsync();
        }

        public async Task<List<RequestReportForm>> GetListReportRequestForRequestorAsync(int UserId)
        {
            return await _dbContext.RequestReportForms.Where(r => r.CreatedBy == UserId)
                .Include(r => r.Creator)
                .Include(r => r.Asset)
                .ToListAsync();
        }

        public async Task<List<RequestReportForm>> GetListRequestforManager(int userId, string role)
        {
            var staffIds = await GetStaffManageByManagerId(userId);

            if (role == "WarehouseManager")
            {
                return await _dbContext.RequestReportForms
                    .Where(r => staffIds.Contains(r.CreatedBy) && r.WarehouseID != null)
                    .Include(r => r.Creator)
                    .Include(r => r.Asset)
                    .ToListAsync();
            }
            else if (role == "AssetsManager")
            {
                var disallowedUserIds = await _dbContext.Users
                .Where(u => u.RoleID == 2 || u.RoleID == 4 || u.UserID == userId)
                .Select(u => u.UserID)
                .ToListAsync();

                return await _dbContext.RequestReportForms
                    .Where(r => r.WarehouseID == null && !disallowedUserIds.Contains(r.CreatedBy))
                    .Include(r => r.Creator)
                    .Include(r => r.Asset)
                    .ToListAsync();
            }
            else if(role == "GeneralManager")
            {
                return await _dbContext.RequestReportForms
                    .Where(r => staffIds.Contains(r.CreatedBy))
                    .Include(r => r.Creator)
                    .Include(r => r.Asset)
                    .ToListAsync();
            }

            return new List<RequestReportForm>();
        }

        public async Task<RequestReportForm> GetRequestReportFromIdAsync(int id)
        {
            return await _dbContext.RequestReportForms
                        .Include(r => r.Warehouse)
                        .Include(r => r.Asset)
                        .Include(r => r.Creator)
                        .FirstOrDefaultAsync(r => r.RequestID == id);
        }

        public async Task<List<int>> GetStaffManageByManagerId(int userId)
        {
            return await _dbContext.Users.Where(u => u.ManagerID == userId)
                .Select(u => u.UserID)
                .ToListAsync();
        }

        public async Task RemoveRequestReportAsync(RequestReportForm request)
        {
             _dbContext.RequestReportForms.Remove(request);
            await _dbContext.SaveChangesAsync();
        }

        public async Task UpdateRequestReportAsync(RequestReportForm request)
        {
           _dbContext.RequestReportForms.Update(request);
            await _dbContext.SaveChangesAsync();
        }
    }
}
