using Microsoft.EntityFrameworkCore;
using TravelBooking.Application.Common.Requests;
using TravelBooking.Application.Common.Results;
using TravelBooking.Application.Interfaces;
using TravelBooking.Data;
using TravelBooking.Models;

namespace TravelBooking.Application.Services;

public class BookingService : IBookingService
{
    private readonly ApplicationDbContext _context;

    public BookingService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<BookSeatResult> BookSeatAsync(
        Guid tourBusId,
        int seatNumber,
        Guid touristId,
        string userId)
    {
        // 1. Проверяем TourBus
        var tourBus = await _context.TourBuses
            .Include(x => x.Tour)
            .FirstOrDefaultAsync(x => x.Id == tourBusId);

        if (tourBus == null || tourBus.Tour.IsDeleted)
            return BookSeatResult.Fail("Тур-автобус не найден");

        // 2. Проверка дубля брони (КРИТИЧЕСКАЯ)
        var exists = await _context.Bookings
            .AnyAsync(x =>
                x.TourBusId == tourBusId &&
                x.SeatNumber == seatNumber);

        if (exists)
            return BookSeatResult.Fail("Место уже занято");

        // 3. Создаем бронирование
        var booking = new Booking
        {
            Id = Guid.NewGuid(),
            TourBusId = tourBusId,
            TouristId = touristId,
            SeatNumber = seatNumber,
            CreatedByUserId = userId,
            CreatedAt = DateTime.UtcNow,
            IsDeleted = false
        };

        _context.Bookings.Add(booking);

        // 4. Сохраняем
        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            return BookSeatResult.Fail("Место уже занято (конфликт)");
        }

        return BookSeatResult.Ok(booking.Id);
    }

    public async Task<BookSeatResult> BookPassengerAsync(BookPassengerRequest request, string userId)
    {
        var tourBus = await _context.TourBuses
            .Include(x => x.Tour)
            .Include(x => x.Bus)
                .ThenInclude(x => x.BusType)
            .FirstOrDefaultAsync(x => x.Id == request.TourBusId && !x.IsDeleted);

        if (tourBus == null || tourBus.Tour.IsDeleted)
            return BookSeatResult.Fail("Тур-автобус не найден");

        if (request.SeatNumber < 1 || request.SeatNumber > tourBus.Bus.BusType.SeatCount)
            return BookSeatResult.Fail("Некорректный номер места");

        var exists = await _context.Bookings
            .AnyAsync(x => x.TourBusId == request.TourBusId && x.SeatNumber == request.SeatNumber);

        if (exists)
            return BookSeatResult.Fail("Место уже занято");

        var organizationName = string.IsNullOrWhiteSpace(request.OrganizationName)
            ? "Частные туристы"
            : request.OrganizationName.Trim();

        var organization = await _context.Organizations
            .FirstOrDefaultAsync(x => x.Name == organizationName && !x.IsDeleted);

        if (organization == null)
        {
            organization = new Organization
            {
                Id = Guid.NewGuid(),
                Name = organizationName,
                CreatedAt = DateTime.UtcNow,
                IsDeleted = false
            };

            _context.Organizations.Add(organization);
        }

        var tourist = new Tourist
        {
            Id = Guid.NewGuid(),
            FullName = request.FullName.Trim(),
            Phone = string.IsNullOrWhiteSpace(request.Phone) ? null : request.Phone.Trim(),
            Comment = string.IsNullOrWhiteSpace(request.Comment) ? null : request.Comment.Trim(),
            Organization = organization,
            CreatedAt = DateTime.UtcNow,
            IsDeleted = false
        };

        var booking = new Booking
        {
            Id = Guid.NewGuid(),
            TourBusId = request.TourBusId,
            Tourist = tourist,
            SeatNumber = request.SeatNumber,
            CreatedByUserId = userId,
            CreatedAt = DateTime.UtcNow,
            IsDeleted = false
        };

        _context.Tourists.Add(tourist);
        _context.Bookings.Add(booking);

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            return BookSeatResult.Fail("Место уже занято (конфликт)");
        }

        return BookSeatResult.Ok(booking.Id);
    }
}
