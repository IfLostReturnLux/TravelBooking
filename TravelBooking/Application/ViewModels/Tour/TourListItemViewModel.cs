namespace TravelBooking.Application.ViewModels.Tour;

public class TourListItemViewModel
{
    public Guid Id { get; set; }

    public string Name { get; set; } = "";

    public DateOnly Date { get; set; }

    public int BusCount { get; set; }

    public int TotalSeats { get; set; }

    public int BookedSeats { get; set; }

    public int FreeSeats => TotalSeats - BookedSeats;
}