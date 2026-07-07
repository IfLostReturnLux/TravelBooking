namespace TravelBooking.Areas.Admin.ViewModels;

public class BusTypeViewModel
{
    public Guid Id { get; set; }

    public string Name { get; set; } = "";

    public int SeatCount { get; set; }
}