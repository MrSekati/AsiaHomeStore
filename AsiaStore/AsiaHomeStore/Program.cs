using Asia.DataAccess.Data;
using Asia.DataAccess.Repository;
using Asia.DataAccess.Repository.IRepository;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Asia.Utility;
using Asia.Models;
using Microsoft.AspNetCore.Identity.UI.Services;




var builder = WebApplication.CreateBuilder(args);
//register dependecy ijnjection
// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<ApplicationDbContext>(options=>
options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddRazorPages();
builder.Services.AddIdentity<ApplicationUser,IdentityRole>(options=> options.SignIn.RequireConfirmedAccount=true).AddEntityFrameworkStores<ApplicationDbContext>().AddDefaultTokenProviders();


builder.Services.AddScoped<IFridgeTypeRepository, FridgeTypeRepository>();
builder.Services.AddScoped<IFridgeRepository, FridgeRepository>();
builder.Services.AddScoped<IContactUsRepository, ContactUsRepository>();
builder.Services.AddScoped<ICustomerRepository, CustomerRepository>();

builder.Services.AddScoped<ISupplierRepository, SupplierRepository>();
builder.Services.AddScoped<IDeliveryNoteRepository, DeliveryNoteRepository>();
builder.Services.AddScoped<IOrderedItemRepository, OrderedItemRepository>();
builder.Services.AddScoped<IFaultNotificationRepository, FaultNotificationRepository>();
builder.Services.AddScoped<IFaultReportRepository, FaultReportRepository>();
builder.Services.AddScoped<IFaultTechnicianRepository, FaultTechnicianRepository>();
builder.Services.AddScoped<IFridgeFaultRepository, FridgeFaultRepository>();
builder.Services.AddScoped<IFridgeMaintenanceRequestRepository, FridgeMaintenanceRequestRepository>();
builder.Services.AddScoped<IFridgeRequestRepository, FridgeRequestRepository>();
builder.Services.AddScoped<IFridgeServiceRecordRepository, FridgeServiceRecordRepository>();
builder.Services.AddScoped<IQuotationRepository, QuotationRepository>();
builder.Services.AddScoped<IPurchaseOrderRepository, PurchaseOrderRepository>();
builder.Services.AddScoped<IPurchaseRequestRepository, PurchaseRequestRepository>();
builder.Services.AddScoped<IRequestForQuotationRepository, RequestForQuotationRepository>();
builder.Services.AddScoped<IMaintenanceRecordRepository, MaintenanceRecordRepository>();
builder.Services.AddScoped<IMaintenanceReportRepository, MaintenanceReportRepository>();
builder.Services.AddScoped<IMaintenanceScheduleRepository, MaintenanceScheduleRepository>();
builder.Services.AddScoped<IPurchasingManagerRepository, PurchasingManagerRepository>();
builder.Services.AddScoped<IRepairScheduleRepository, RepairScheduleRepository>();
builder.Services.AddScoped<IMaintenanceTechnicianRepository, MaintenanceTechnicianRepository>();
builder.Services.AddScoped<IRequestedItemRepository, RequestedItemRepository>();
builder.Services.AddScoped<IRFQItemRepository, RFQItemRepository>();
builder.Services.AddScoped<IServiceHistoryRepository, ServiceHistoryRepository>();
builder.Services.AddScoped<IEmailSender, EmailSender>();
var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapRazorPages();
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
