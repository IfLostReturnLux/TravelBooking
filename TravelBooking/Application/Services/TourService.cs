using Microsoft.EntityFrameworkCore;
using TravelBooking.Application.Interfaces;
using TravelBooking.Application.ViewModels.Tour;
using TravelBooking.Data;
using TravelBooking.Models;

namespace TravelBooking.Application.Services;

public class TourService : ITourService
{
    private readonly ApplicationDbContext _context;

    public TourService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<TourMonthViewModel> GetMonthAsync(int year, int month)
    {
        var tours = await _context.Tours

            .Include(x => x.TourBuses)
                .ThenInclude(tb => tb.Bus)
                    .ThenInclude(b => b.BusType)

            .Include(x => x.TourBuses)
                .ThenInclude(tb => tb.Bookings)

            .Where(x =>
                x.Date.Year == year &&
                x.Date.Month == month &&
                !x.IsDeleted)

            .OrderBy(x => x.Date)

            .ToListAsync();

        var model = new TourMonthViewModel
        {
            Year = year,
            Month = month,
            MonthName = new DateTime(year, month, 1).ToString("MMMM")
        };

        foreach (var tour in tours)
        {
            model.Tours.Add(new TourListItemViewModel
            {
                Id = tour.Id,

                Name = tour.Name,

                Date = tour.Date,

                BusCount = tour.TourBuses.Count,

                TotalSeats = tour.TourBuses.Sum(x => x.Bus.BusType.SeatCount),

                BookedSeats = tour.TourBuses.Sum(x => x.Bookings.Count)
            });
        }

        return model;
    }

    public async Task<TourDetailsViewModel> GetDetailsAsync(Guid tourId)
    {
        var tour = await _context.Tours
            .Where(t => t.Id == tourId && !t.IsDeleted)
            .Select(t => new TourDetailsViewModel
            {
                Id = t.Id,
                Name = t.Name,
                Date = t.Date,

                Buses = t.TourBuses
                    .Where(tb => !tb.IsDeleted)
                    .Select(tb => new TourBusViewModel
                    {
                        TourBusId = tb.Id,
                        BusName = tb.Bus.RegistrationNumber,
                        BusType = tb.Bus.BusType.Name,
                        DriverName = tb.DriverName,
                        Notes = tb.Notes,
                        SeatCount = tb.Bus.BusType.SeatCount,
                        BookedSeats = tb.Bookings.Count
                    })
                    .ToList()
            })
            .FirstOrDefaultAsync();

        if (tour == null)
            throw new Exception("Tour not found");

        tour.AddBus = new TourAddBusViewModel
        {
            TourId = tour.Id,
            BusTypes = await GetBusTypesAsync()
        };

        return tour;
    }

    public async Task<Guid> CreateAsync(TourCreateViewModel model)
    {
        var tour = new Tour
        {
            Id = Guid.NewGuid(),
            Name = model.Name.Trim(),
            Date = model.Date,
            Status = model.Status,
            Comment = string.IsNullOrWhiteSpace(model.Comment) ? null : model.Comment.Trim(),
            CreatedAt = DateTime.UtcNow,
            IsDeleted = false
        };

        _context.Tours.Add(tour);
        await _context.SaveChangesAsync();

        return tour.Id;
    }

    public async Task<Guid> AddBusAsync(TourAddBusViewModel model)
    {
        var tourExists = await _context.Tours
            .AnyAsync(x => x.Id == model.TourId && !x.IsDeleted);

        if (!tourExists)
            throw new Exception("Tour not found");

        var busTypeExists = await _context.BusTypes
            .AnyAsync(x => x.Id == model.BusTypeId && !x.IsDeleted);

        if (!busTypeExists)
            throw new Exception("Bus type not found");

        var registrationNumber = model.RegistrationNumber.Trim();

        var bus = await _context.Buses
            .FirstOrDefaultAsync(x => x.RegistrationNumber == registrationNumber && !x.IsDeleted);

        if (bus == null)
        {
            bus = new Bus
            {
                Id = Guid.NewGuid(),
                RegistrationNumber = registrationNumber,
                GarageNumber = string.IsNullOrWhiteSpace(model.GarageNumber) ? null : model.GarageNumber.Trim(),
                BusTypeId = model.BusTypeId,
                IsActive = true,
                CreatedAt = DateTime.UtcNow,
                IsDeleted = false
            };

            _context.Buses.Add(bus);
        }

        var alreadyAdded = await _context.TourBuses
            .AnyAsync(x => x.TourId == model.TourId && x.BusId == bus.Id && !x.IsDeleted);

        if (alreadyAdded)
            throw new InvalidOperationException("Этот автобус уже добавлен в тур");

        var tourBus = new TourBus
        {
            Id = Guid.NewGuid(),
            TourId = model.TourId,
            BusId = bus.Id,
            DriverName = Normalize(model.DriverName),
            DriverPhone = Normalize(model.DriverPhone),
            SecondDriverName = Normalize(model.SecondDriverName),
            SecondDriverPhone = Normalize(model.SecondDriverPhone),
            CarrierName = Normalize(model.CarrierName),
            GuideName = Normalize(model.GuideName),
            GuidePhone = Normalize(model.GuidePhone),
            SecondGuideName = Normalize(model.SecondGuideName),
            SecondGuidePhone = Normalize(model.SecondGuidePhone),
            Notes = Normalize(model.Notes),
            CreatedAt = DateTime.UtcNow,
            IsDeleted = false
        };

        _context.TourBuses.Add(tourBus);
        await _context.SaveChangesAsync();

        return tourBus.Id;
    }

    public async Task RemoveBusAsync(Guid tourBusId)
    {
        var tourBus = await _context.TourBuses
            .FirstOrDefaultAsync(x => x.Id == tourBusId && !x.IsDeleted);

        if (tourBus == null)
            throw new Exception("Автобус тура не найден");

        tourBus.IsDeleted = true;
        tourBus.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
    }

    private static string? Normalize(string? value)
    {
        return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }

    private async Task<List<BusTypeOptionViewModel>> GetBusTypesAsync()
    {
        return await _context.BusTypes
            .AsNoTracking()
            .Where(x => !x.IsDeleted)
            .OrderBy(x => x.SeatCount)
            .ThenBy(x => x.Name)
            .Select(x => new BusTypeOptionViewModel
            {
                Id = x.Id,
                Name = x.Name,
                SeatCount = x.SeatCount
            })
            .ToListAsync();
    }
}
