namespace TravelBooking.Application.ViewModels.Bus;

public class SeatViewModel
{
    public int Number { get; set; }

    public bool IsBooked { get; set; }

    public string? TouristName { get; set; }

    public Guid? BookingId { get; set; }
}