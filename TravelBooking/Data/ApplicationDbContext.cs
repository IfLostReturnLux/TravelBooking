using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using TravelBooking.Identity;
using TravelBooking.Models;

namespace TravelBooking.Data;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Tour> Tours => Set<Tour>();
    public DbSet<Bus> Buses => Set<Bus>();
    public DbSet<BusType> BusTypes => Set<BusType>();
    public DbSet<TourBus> TourBuses => Set<TourBus>();
    public DbSet<Tourist> Tourists => Set<Tourist>();
    public DbSet<Booking> Bookings => Set<Booking>();
    public DbSet<Organization> Organizations => Set<Organization>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
    }
}