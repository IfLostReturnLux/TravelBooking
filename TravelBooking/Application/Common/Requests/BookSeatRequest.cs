namespace TravelBooking.Application.Common.Requests;

public class BookSeatRequest
{
    public Guid TourBusId { get; set; }

    public int SeatNumber { get; set; }

    public Guid TouristId { get; set; }
}