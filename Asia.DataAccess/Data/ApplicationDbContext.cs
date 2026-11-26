using Asia.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Asia.DataAccess.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<FridgeType> FridgeTypes { get; set; }
        public DbSet<Customer>Customer { get; set; }
        public DbSet<Fridge> Fridge { get; set; }
        public DbSet<ContactUs> contactUs { get; set; }
        public DbSet<Supplier> Suppliers { get; set; }
        public DbSet<DeliveryNote> DeliveryNotes { get; set; }
        public DbSet<OrderedItem> OrderedItems { get; set; }

        public DbSet<PurchaseOrder> PurchaseOrders { get; set; }
        public DbSet<PurchasingManager> PurchasingManagers { get; set; }
        public DbSet<Quotation> Quotations { get; set; }
        public DbSet<RequestedItem> RequestedItems { get; set; }    
        public DbSet<FridgeFault> FridgeFaults { get; set; }
        public DbSet<FaultTechnician> FaultTechnicians { get; set; }
        public DbSet<FaultReport> FaultReports { get; set; }
        public DbSet<FridgeRequest> FridgeRequests { get; set; }
        public DbSet<RepairSchedule> RepairSchedules { get; set; }
        public DbSet<FaultNotification> FaultNotifications { get; set; }
        public DbSet<MaintenanceTechnician> MaintenanceTechnicians { get; set; }
        public DbSet<FridgeServiceRecord> FridgeServiceRecords { get; set; }
        public DbSet<ServiceHistory> ServiceHistories { get; set; }
        public DbSet<MaintenanceReport> MaintenanceReports { get; set; }
        public DbSet<FridgeMaintenanceRequest> FridgeMaintenanceRequests { get; set; }
        public DbSet<PurchaseRequest> PurchaseRequests { get; set; }

        public DbSet<RequestForQuotation> RequestForQuotations { get; set; }
        public DbSet<MaintenanceRecord> MaintenanceRecords { get; set; }

        public DbSet<MaintenanceSchedule> MaintenanceSchedules { get; set; }
        public DbSet<RFQItem> RFQItems { get; set; }
        public DbSet<Users> users { get; set; }
        public DbSet<ApplicationUser> ApplicationUsers { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<ApplicationUser>().ToTable("AspNetUsers");

            
        }
    }
}
