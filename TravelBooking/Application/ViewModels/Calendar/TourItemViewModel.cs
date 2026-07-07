namespace TravelBooking.Application.ViewModels.Calendar;

public class TourItemViewModel
{
    public Guid TourId { get; set; }

    public string Name { get; set; } = "";

    public DateOnly Date { get; set; }
}