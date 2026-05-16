using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MvcReports.Data;
using MvcReports.Models;
using MvcReports.Services;

var builder = WebApplication.CreateBuilder(args);

// Add db context: 
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new Exception("Connection string not found!");
builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlServer(connectionString));

// Add custom identity: 
builder.Services.AddDefaultIdentity<ApplicationUser>(options => options.SignIn.RequireConfirmedAccount = false).AddEntityFrameworkStores<AppDbContext>();

// Register email service
builder.Services.AddScoped<IEmailService,EmailService>();

// Add services to the container.
builder.Services.AddControllersWithViews();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Account}/{action=Login}/{id?}");

app.Run();
