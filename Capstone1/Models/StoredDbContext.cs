using Microsoft.EntityFrameworkCore;

namespace Capstone.Models
{
    public class StoredDbContext : DbContext
    {

        public StoredDbContext(DbContextOptions<StoredDbContext> option) : base(option)

        {

        }

        public DbSet<DeletedUser> DeletedUsers { get; set; }
        public DbSet<DeletedAsset> DeletedAssets { get; set; }
        public DbSet<DeletedWarehouse> DeletedWarehouses { get; set; }
        public DbSet<DeletedAssetAssigned> DeletedAssetAssigneds { get; set; }
        public DbSet<DeletedAssetMovement> DeletedAssetMovements { get; set; }
        public DbSet<DeletedRequestApproval> DeletedRequestApprovals { get; set; }
        public DbSet<DeletedRequestReportForm> DeletedRequestReportForms { get; set; }
        public DbSet<DeletedWarehouseManager> DeletedWarehouseManagers { get; set; }
        public DbSet<DeletedWork> DeletedWorks { get; set; }
        public DbSet<DeletedWorkAssigned> DeletedWorkAssigneds { get; set; }
        public DbSet<DeletedFiles> DeletedFiles { get; set; }

        //protected override void OnModelCreating(ModelBuilder modelBuilder)
        //{
        //    modelBuilder.Entity<Asset>().Ignore(a => a.User);
        //    modelBuilder.Entity<Asset>().Ignore(a => a.UserID);
        //    modelBuilder.Entity<Asset>().Ignore(a => a.Warehouse);
        //    modelBuilder.Entity<Asset>().Ignore(a => a.WarehouseID);
        //    modelBuilder.Entity<User>().Ignore(u => u.Assets);
        //    modelBuilder.Entity<User>().Ignore(u => u.Manager);
        //    modelBuilder.Entity<User>().Ignore(u => u.ManagerID);
        //    modelBuilder.Entity<User>().Ignore(u => u.Role);
        //    modelBuilder.Entity<User>().Ignore(u => u.RoleID);
        //    modelBuilder.Entity<WarehouseManager>().Ignore(u => u.Warehouse);
        //    modelBuilder.Entity<WarehouseManager>().Ignore(u => u.WarehouseID);
        //    modelBuilder.Entity<WarehouseManager>().Ignore(u => u.User);
        //    modelBuilder.Entity<WarehouseManager>().Ignore(u => u.UserID);
        //    modelBuilder.Entity<AssetMovement>().Ignore(u => u.Asset);
        //    modelBuilder.Entity<AssetMovement>().Ignore(u => u.AssetID);
        //    modelBuilder.Entity<AssetMovement>().Ignore(u => u.FromWarehouse);
        //    modelBuilder.Entity<AssetMovement>().Ignore(u => u.FromWarehouseID);
        //    modelBuilder.Entity<AssetMovement>().Ignore(u => u.ToWarehouse);
        //    modelBuilder.Entity<AssetMovement>().Ignore(u => u.ToWarehouseID);
        //    modelBuilder.Entity<RequestReportForm>().Ignore(u => u.Asset);
        //    modelBuilder.Entity<RequestReportForm>().Ignore(u => u.AssetID);
        //    modelBuilder.Entity<RequestReportForm>().Ignore(u => u.Warehouse);
        //    modelBuilder.Entity<RequestReportForm>().Ignore(u => u.WarehouseID);
        //    modelBuilder.Entity<RequestReportForm>().Ignore(u => u.CreatedBy);
        //    modelBuilder.Entity<RequestReportForm>().Ignore(u => u.Creator);
        //    modelBuilder.Entity<Work>().Ignore(u => u.CreateBy);
        //    modelBuilder.Entity<Work>().Ignore(u => u.Creator);
        //    modelBuilder.Entity<Work>().Ignore(u => u.Asset);
        //    modelBuilder.Entity<Work>().Ignore(u => u.AssetID);
        //    modelBuilder.Entity<WorkAssigned>().Ignore(u => u.Work);
        //    modelBuilder.Entity<WorkAssigned>().Ignore(u => u.WorkID);
        //    modelBuilder.Entity<WorkAssigned>().Ignore(u => u.User);
        //    modelBuilder.Entity<WorkAssigned>().Ignore(u => u.UserID);
        //    modelBuilder.Entity<AssetAssigned>().Ignore(u => u.User);
        //    modelBuilder.Entity<AssetAssigned>().Ignore(u => u.UserID);
        //    modelBuilder.Entity<AssetAssigned>().Ignore(u => u.Asset);
        //    modelBuilder.Entity<AssetAssigned>().Ignore(u => u.AssetID);
        //    modelBuilder.Entity<AssetAssigned>().Ignore(u => u.AssignedBy);
        //    modelBuilder.Entity<AssetAssigned>().Ignore(u => u.UserID);
        //    modelBuilder.Entity<AssetMovement>().Ignore(u => u.Asset);
        //    modelBuilder.Entity<RequestApproval>().Ignore(u => u.Request);
        //    modelBuilder.Entity<RequestApproval>().Ignore(u => u.RequestID);
        //    modelBuilder.Entity<RequestApproval>().Ignore(u => u.ApproveBy);
        //    modelBuilder.Entity<RequestApproval>().Ignore(u => u.Approver);
        //    modelBuilder.Entity<Files>().Ignore(u => u.Asset);
        //    modelBuilder.Entity<Files>().Ignore(u => u.AssetID);
        //    modelBuilder.Entity<Warehouse>().Ignore(u => u.RequestReportForms);



        //}
    }
}
