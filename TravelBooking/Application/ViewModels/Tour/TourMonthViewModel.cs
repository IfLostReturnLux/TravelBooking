namespace TravelBooking.Application.ViewModels.Tour;

public class TourMonthViewModel
{
    public int Year { get; set; }

    public int Month { get; set; }

    public string MonthName { get; set; } = "";

    public List<TourListItemViewModel> Tours { get; set; }
        = [];
}