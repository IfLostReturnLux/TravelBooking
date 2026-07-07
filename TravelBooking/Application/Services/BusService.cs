using Microsoft.EntityFrameworkCore;
using TravelBooking.Application.Interfaces;
using TravelBooking.Application.ViewModels.Bus;
using TravelBooking.Data;

namespace TravelBooking.Application.Services;

public class BusService : IBusService
{
    private readonly ApplicationDbContext _context;

    public BusService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<BusSeatMapViewModel> GetSeatMapAsync(Guid tourBusId)
    {
        var tourBus = await _context.TourBuses
            .Where(tb => tb.Id == tourBusId)
            .Select(tb => new
            {
                tb.Id,
                tb.TourId,
                TourName = tb.Tour.Name,
                TourDate = tb.Tour.Date,
                BusName = tb.Bus.RegistrationNumber,
                BusTypeName = tb.Bus.BusType.Name,
                SeatCount = tb.Bus.BusType.SeatCount,
                tb.CarrierName,
                tb.DriverName,
                tb.DriverPhone,
                tb.SecondDriverName,
                tb.SecondDriverPhone,
                tb.GuideName,
                tb.GuidePhone,
                tb.SecondGuideName,
                tb.SecondGuidePhone,
                tb.Notes,

                Bookings = tb.Bookings
                    .Select(b => new
                    {
                        b.SeatNumber,
                        TouristName = b.Tourist.FullName,
                        b.Id
                    })
            })
            .FirstOrDefaultAsync();

        if (tourBus == null)
            throw new Exception("TourBus not found");

        var booked = tourBus.Bookings.ToDictionary(
            x => x.SeatNumber,
            x => x);

        var seats = new List<SeatViewModel>();

        for (int i = 1; i <= tourBus.SeatCount; i++)
        {
            if (booked.TryGetValue(i, out var b))
            {
                seats.Add(new SeatViewModel
                {
                    Number = i,
                    IsBooked = true,
                    TouristName = b.TouristName,
                    BookingId = b.Id
                });
            }
            else
            {
                seats.Add(new SeatViewModel
                {
                    Number = i,
                    IsBooked = false
                });
            }
        }

        return new BusSeatMapViewModel
        {
            TourBusId = tourBus.Id,
            TourId = tourBus.TourId,
            TourName = tourBus.TourName,
            TourDate = tourBus.TourDate,
            BusName = tourBus.BusName,
            BusTypeName = tourBus.BusTypeName,
            CarrierName = tourBus.CarrierName,
            DriverName = tourBus.DriverName,
            DriverPhone = tourBus.DriverPhone,
            SecondDriverName = tourBus.SecondDriverName,
            SecondDriverPhone = tourBus.SecondDriverPhone,
            GuideName = tourBus.GuideName,
            GuidePhone = tourBus.GuidePhone,
            SecondGuideName = tourBus.SecondGuideName,
            SecondGuidePhone = tourBus.SecondGuidePhone,
            Notes = tourBus.Notes,
            SeatCount = tourBus.SeatCount,
            Seats = seats,
            EditBus = new EditTourBusViewModel
            {
                TourBusId = tourBus.Id,
                RegistrationNumber = tourBus.BusName,
                BusTypeName = tourBus.BusTypeName,
                SeatCount = tourBus.SeatCount,
                CarrierName = tourBus.CarrierName,
                DriverName = tourBus.DriverName,
                DriverPhone = tourBus.DriverPhone,
                SecondDriverName = tourBus.SecondDriverName,
                SecondDriverPhone = tourBus.SecondDriverPhone,
                GuideName = tourBus.GuideName,
                GuidePhone = tourBus.GuidePhone,
                SecondGuideName = tourBus.SecondGuideName,
                SecondGuidePhone = tourBus.SecondGuidePhone,
                Notes = tourBus.Notes
            }
        };
    }

    public async Task UpdateTourBusAsync(EditTourBusViewModel model)
    {
        var tourBus = await _context.TourBuses
            .Include(x => x.Bus)
                .ThenInclude(x => x.BusType)
            .FirstOrDefaultAsync(x => x.Id == model.TourBusId && !x.IsDeleted);

        if (tourBus == null)
            throw new Exception("Автобус тура не найден");

        var registrationNumber = model.RegistrationNumber.Trim();

        var exists = await _context.Buses
            .AnyAsync(x =>
                x.Id != tourBus.BusId &&
                x.RegistrationNumber == registrationNumber &&
                !x.IsDeleted);

        if (exists)
            throw new InvalidOperationException("Автобус с таким номером уже существует");

        tourBus.Bus.RegistrationNumber = registrationNumber;
        tourBus.CarrierName = Normalize(model.CarrierName);
        tourBus.DriverName = Normalize(model.DriverName);
        tourBus.DriverPhone = Normalize(model.DriverPhone);
        tourBus.SecondDriverName = Normalize(model.SecondDriverName);
        tourBus.SecondDriverPhone = Normalize(model.SecondDriverPhone);
        tourBus.GuideName = Normalize(model.GuideName);
        tourBus.GuidePhone = Normalize(model.GuidePhone);
        tourBus.SecondGuideName = Normalize(model.SecondGuideName);
        tourBus.SecondGuidePhone = Normalize(model.SecondGuidePhone);
        tourBus.Notes = Normalize(model.Notes);
        tourBus.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
    }

    private static string? Normalize(string? value)
    {
        return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }
}
