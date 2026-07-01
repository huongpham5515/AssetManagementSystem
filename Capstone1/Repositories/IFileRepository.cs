using Capstone.Models;

namespace Capstone1.Repositories
{
    public interface IFileRepository
    {
        Task AddFileAsync(Files file);
        Task<Files> GetFileByIdAsync(int fileId);
        Task ArchiveAndDeleteFileAsync(Files file, string deletedBy);
        Task<List<Files>> GetFilesByAssetIdAsync(int assetId);
    }
}
