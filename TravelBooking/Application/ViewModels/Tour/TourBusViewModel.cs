namespace TravelBooking.Application.ViewModels.Tour;

public class TourBusViewModel
{
    public Guid TourBusId { get; set; }

    public string BusName { get; set; } = "";

    public string BusType { get; set; } = "";

    public string? DriverName { get; set; }

    public string? Notes { get; set; }

    public int SeatCount { get; set; }

    public int BookedSeats { get; set; }

    public int FreeSeats => SeatCount - BookedSeats;
}
