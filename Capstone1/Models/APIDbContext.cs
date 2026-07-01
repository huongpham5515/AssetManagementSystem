using Capstone.Handler;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;


namespace Capstone.Models
{
    public class APIDbContext : DbContext
    {
        public APIDbContext(DbContextOptions<APIDbContext> option) : base(option)

        {

        }
       
        public DbSet<User> Users { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<Asset> Assets { get; set; }
        public DbSet<Warehouse> Warehouses { get; set; }
        public DbSet<AssetAssigned> AssetAssigneds { get; set; }
        public DbSet<AssetMovement> AssetMovements { get; set; }
        public DbSet<RequestApproval> RequestApprovals { get; set; }
        public DbSet<RequestReportForm> RequestReportForms { get; set; }
        public DbSet<WarehouseManager> WarehouseManagers { get; set; }
        public DbSet<Work> Works { get; set; }
        public DbSet<WorkAssigned> WorkAssigneds { get; set; }
        public DbSet<Notification> Notifications { get; set; }
        public DbSet<Files> Files { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);


            modelBuilder.Entity<Asset>()
              .HasOne(a => a.Warehouse)
              .WithMany(b => b.Assets)
              .HasForeignKey(a => a.WarehouseID)
              .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<AssetAssigned>()
                .HasOne(a => a.Asset)
                .WithMany(b => b.AssetAssignments)
                .HasForeignKey(a => a.AssetID)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<AssetAssigned>()
                .HasOne(a => a.User)
                .WithMany(b => b.AssetAssignments)
                .HasForeignKey(a => a.UserID)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<AssetMovement>()
              .HasOne(a => a.Asset)
              .WithMany(b => b.Movements)
              .HasForeignKey(a => a.AssetID)
              .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<AssetMovement>()
                .HasOne(a => a.FromWarehouse)
                .WithMany(b => b.AssetMovementsFrom)
                .HasForeignKey(a => a.FromWarehouseID)
                 .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<AssetMovement>()
                .HasOne(a => a.ToWarehouse)
                .WithMany(b => b.AssetMovementsTo)
                .HasForeignKey(a => a.ToWarehouseID)
                 .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Notification>()
                .HasOne(a => a.User)
                .WithMany(b => b.Notifications)
                .HasForeignKey(a => a.UserID)
                .OnDelete(DeleteBehavior.Restrict);

            //modelBuilder.Entity<Notification>()
            //    .HasOne(a => a.Request)
            //    .WithMany(b => b.Notifications)
            //    .HasForeignKey(a => a.RequestID)
            //    .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<WarehouseManager>()
                .HasOne(a => a.User)
                .WithMany(b => b.Warehouses)
                .HasForeignKey(a => a.UserID)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<WarehouseManager>()
                .HasOne(a => a.Warehouse)
                .WithMany(b => b.Managers)
                .HasForeignKey(a => a.WarehouseID)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<WorkAssigned>()
                .HasOne(a => a.Work)
                .WithMany(b => b.Assignments)
                .HasForeignKey(a => a.WorkID)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<WorkAssigned>()
                .HasOne(a => a.User)
                .WithMany(b => b.WorkAssignments)
                .HasForeignKey(a => a.UserID)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Files>()
                .HasOne(a => a.Asset)
                .WithMany(b => b.Files)
                .HasForeignKey(a => a.AssetID)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<RequestReportForm>()
                .HasOne(a => a.Asset)
                .WithMany(b => b.RequestReports)
                .HasForeignKey(a => a.AssetID)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<RequestReportForm>()
                .HasOne(a => a.Creator)
                .WithMany(b => b.RequestForms)
                .HasForeignKey(a => a.CreatedBy)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<RequestReportForm>()
                .HasOne(a => a.Warehouse)
                .WithMany(b => b.RequestReportForms)
                .HasForeignKey(a => a.WarehouseID).
                OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<RequestApproval>()
                .HasOne(a => a.Request)
                .WithMany(b => b.Approvals)
                .HasForeignKey(a => a.RequestID)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<RequestApproval>()
                .HasOne(a => a.Approver)
                .WithMany(b => b.RequestApprovals)
                .HasForeignKey(a => a.ApproveBy)
                .OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<AssetAssigned>()
                .HasOne(a => a.AssignedBy)
                .WithMany()
                .HasForeignKey(a => a.AssignedByID)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Role>().HasData(
                 new Role { RoleID = 1, RoleName = "Admin" },
                 new Role { RoleID = 2, RoleName = "GeneralManager" },
                 new Role { RoleID = 3, RoleName = "AssetsManager" },
                 new Role { RoleID = 4, RoleName = "WarehouseManager" },
                 new Role { RoleID = 5, RoleName = "Staff" },
                 new Role { RoleID = 6, RoleName = "TechnicalStaff" },
                 new Role { RoleID = 7, RoleName = "WarehouseStaff" }
            );

            modelBuilder.Entity<User>().HasData(
                    new User
                    {
                        UserID = 1,
                        RoleID = 1,
                        Email = "admin@example.com",
                        FullName = "System Administrator",
                        Password = PasswordHandler.HashPassword("admin123"),
                        Username = "admin",
                        Department = "IT",
                        DateOfBirth = new DateTime(1990, 1, 1),
                        PhoneNumber = "0123456789",
                        Gender = "Male",
                        Status = UserStatus.Active,
                        Avatar = null,
                        ManagerID = null
                    }
             );
        }

    }
}
