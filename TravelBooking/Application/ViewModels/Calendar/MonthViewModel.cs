namespace TravelBooking.Application.ViewModels.Calendar;

public class MonthViewModel
{
    public int Year { get; set; }

    public int MonthNumber { get; set; }

    public string MonthName { get; set; } = "";

    public List<TourItemViewModel> Tours { get; set; } = [];

    public int ToursCount { get; set; }
}
