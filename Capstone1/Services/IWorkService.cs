using System.Security.Claims;
using Capstone.Models;
using Capstone1.DTOs;

namespace Capstone1.Services
{
    public interface IWorkService
    {
        Task<Work> CreateWorkAsync(AddWorkDto dto, ClaimsPrincipal userClaims);
        Task<Work> UpdateWorkAsync(int id, UpdateWorkDto work, ClaimsPrincipal userClaims);

        Task<List<Work>> GetAllWorksAsync(ClaimsPrincipal userClaims);

        Task<Work> GetWorkByIdAsync(int id,ClaimsPrincipal userClaims);
        Task<DeletedWork> DeleteWorkAsync(int workId, ClaimsPrincipal userClaims, string deletedBy);

        Task<List<Work>> GetListWorkAssignedForUser(ClaimsPrincipal userClaims);
        Task<Work> GetAssignedWorkByIdForUserAsync(int workId, ClaimsPrincipal userClaims);

    }
}
