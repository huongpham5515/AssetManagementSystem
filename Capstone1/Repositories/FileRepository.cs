using Capstone.Models;
using Microsoft.EntityFrameworkCore;

namespace Capstone1.Repositories
{
    public class FileRepository : IFileRepository
    {
        private readonly APIDbContext _context;
        private readonly StoredDbContext _storedDbContext;
        public FileRepository(APIDbContext context, StoredDbContext storedContext)
        {
            _context = context;
            _storedDbContext = storedContext;
        }
        public async Task AddFileAsync(Files file)
        {
            await _context.Files.AddAsync(file);
            await _context.SaveChangesAsync();
        }

        public async Task ArchiveAndDeleteFileAsync(Files file, string deletedBy)
        {
            var deletedFileRecord = new DeletedFiles
            {
                FileID = file.FileID,
                AssetID = file.AssetID,
                Name = file.Name,
                Path = file.Path,
                FileSize = file.FileSize,
                CreatedBy = file.CreatedBy,
                CreateDate = file.CreateDate,

                DeletedAt = DateTime.UtcNow,
                DeletedBy = deletedBy
            };
            await _storedDbContext.DeletedFiles.AddAsync(deletedFileRecord);

            _context.Files.Remove(file);

            await _storedDbContext.SaveChangesAsync();
            await _context.SaveChangesAsync();

        }

        public async Task<Files> GetFileByIdAsync(int fileId)
        {
            return await _context.Files.FindAsync(fileId);
        }
        public async Task<List<Files>> GetFilesByAssetIdAsync(int assetId)
        {
            return await _context.Files
                .Where(f => f.AssetID == assetId)
                .ToListAsync();
        }
    }
}
