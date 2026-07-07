using Microsoft.EntityFrameworkCore;
using TravelBooking.Data;

namespace TravelBooking.Application.Services;

public class CleanupService : BackgroundService
{
    private readonly IServiceProvider _services;
    private readonly ILogger<CleanupService> _logger;

    public CleanupService(IServiceProvider services, ILogger<CleanupService> logger)
    {
        _services = services;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await using var scope = _services.CreateAsyncScope();
                var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

                var cutoff = DateTime.UtcNow.AddDays(-30);

                var deletedBookings = await context.Bookings
                    .Where(b => b.IsDeleted && b.CreatedAt < cutoff)
                    .ExecuteDeleteAsync(stoppingToken);

                var deletedTourBuses = await context.TourBuses
                    .Where(tb => tb.IsDeleted && tb.CreatedAt < cutoff)
                    .ExecuteDeleteAsync(stoppingToken);

                var deletedTours = await context.Tours
                    .Where(t => t.IsDeleted && t.CreatedAt < cutoff)
                    .ExecuteDeleteAsync(stoppingToken);

                var total = deletedBookings + deletedTourBuses + deletedTours;
                if (total > 0)
                    _logger.LogInformation("Cleanup: permanently deleted {Total} soft-deleted records", total);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Cleanup service error");
            }

            await Task.Delay(TimeSpan.FromHours(6), stoppingToken);
        }
    }
}
