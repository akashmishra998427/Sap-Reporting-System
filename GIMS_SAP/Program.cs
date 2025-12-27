using BusinessLogic;
using BusinessLogic.ActivityLog;
using BusinessLogic.ReportGenerateHtml;
using BusinessLogic.SAP;
using BusinessLogic.Transfer_Status;
using CommonLogic;
using DBlayer;
using DBlayer.ActivityLog;
using DBlayer.Custom_DB;
using DBlayer.SAP;
using DBlayer.SAP_DB;
using GIMS_SAP.UserActivity;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews(options =>
{
    options.Filters.Add<UserActivity>();
});

builder.Services.AddDistributedMemoryCache();
// session configuration
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
    options.Cookie.Name = "GIMS_SAP.Session";
});

builder.Services.AddHttpContextAccessor();

//Business Layer
builder.Services.AddScoped<ReportGenerateHtml>();
builder.Services.AddScoped<CommonConversions>();
builder.Services.AddScoped<CompanyMaster>();
builder.Services.AddScoped<Transaction_Status>();
builder.Services.AddScoped<PostData_BL>();
builder.Services.AddScoped<MisReportsHtml>();
builder.Services.AddScoped<ActivityLogger>();
builder.Services.AddScoped<CrystalReportFilterBL>();

//DB Layer 
builder.Services.AddScoped<ConnectionClass>();
builder.Services.AddScoped<ReportGenerateData>();
builder.Services.AddScoped<CompanyMasterData>();
builder.Services.AddScoped<Transaction_StatusData>();
builder.Services.AddScoped<PostData_DL>();
builder.Services.AddScoped<AdminLogin>();
builder.Services.AddScoped<MisReportsData>();
builder.Services.AddScoped<QueryAnalyzer>();
builder.Services.AddScoped<LogDataAccess>();
builder.Services.AddScoped<UserActivity>();
builder.Services.AddScoped<CrystalReportFilterDL>();

// For Consuming Crystal Report Service
builder.Services.AddHttpClient();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Admin/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseSession();   // for session configuration
app.UseAuthorization();

app.Use(async (context, next) =>
{
    var filter = context.RequestServices.GetService<UserActivity>();

    await next();
});

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Admin}/{action=Login}/{id?}");

app.Run();