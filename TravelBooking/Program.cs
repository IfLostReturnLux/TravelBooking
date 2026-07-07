using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using TravelBooking.Application.Interfaces;
using TravelBooking.Application.Services;
using TravelBooking.Data;
using TravelBooking.Identity;
using TravelBooking.Models;

var builder = WebApplication.CreateBuilder(args);

#region DATABASE

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("DefaultConnection")));

#endregion

#region IDENTITY

builder.Services
    .AddIdentity<ApplicationUser, IdentityRole>(options =>
    {
        options.Password.RequiredLength = 6;
        options.Password.RequireNonAlphanumeric = false;
        options.Password.RequireUppercase = false;
    })
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders();

#endregion

#region AUTH COOKIE

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Auth/Login";
    options.AccessDeniedPath = "/Auth/Denied";
});

#endregion

#region MVC

builder.Services.AddControllersWithViews();

#endregion

#region APPLICATION SERVICES (НАША АРХИТЕКТУРА)

builder.Services.AddScoped<ICalendarService, CalendarService>();
builder.Services.AddScoped<ITourService, TourService>();
builder.Services.AddScoped<IBusService, BusService>();
builder.Services.AddScoped<IBookingService, BookingService>();
builder.Services.AddScoped<ITouristService, TouristService>();
builder.Services.AddHostedService<CleanupService>();

#endregion

var app = builder.Build();

#region PIPELINE

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

using (var scope = app.Services.CreateScope())
{
    await DbSeeder.SeedAsync(scope.ServiceProvider);
}

#endregion

#region ROUTING (ВАЖНО ДЛЯ AREAS)

app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Auth}/{action=Login}/{id?}");

#endregion

app.Run();
