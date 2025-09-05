using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Assignment_BusApplication.Data;
using Assignment_BusApplication.Models;

var builder = WebApplication.CreateBuilder(args);

// Get MySQL connection string from appsettings.json
var connectionString = builder.Configuration.GetConnectionString("Assignment_BusApplicationContextConnection") 
    ?? throw new InvalidOperationException("Connection string 'Assignment_BusApplicationContextConnection' not found.");

// ✅ Use MySQL instead of SQL Server
builder.Services.AddDbContext<CybBusContext>(options =>
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));

// ✅ Identity setup using the same MySQL DbContext
builder.Services.AddIdentity<IdentityUser, IdentityRole>(options =>
    options.SignIn.RequireConfirmedAccount = true)
    .AddEntityFrameworkStores<CybBusContext>()
    .AddDefaultUI()
    .AddDefaultTokenProviders();

builder.Services.AddRazorPages();

var app = builder.Build();

// Configure the HTTP request pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapRazorPages();

app.Run();
