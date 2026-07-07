using TravelBooking.Application.Common.Results;
using TravelBooking.Application.Common.Requests;

namespace TravelBooking.Application.Interfaces;

public interface IBookingService
{
    Task<BookSeatResult> BookSeatAsync(Guid tourBusId, int seatNumber, Guid touristId, string userId);

    Task<BookSeatResult> BookPassengerAsync(BookPassengerRequest request, string userId);
}
