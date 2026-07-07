namespace TravelBooking.Application.ViewModels.Calendar;

public class TourCalendarViewModel
{
    public int Year { get; set; }

    public List<MonthViewModel> Months { get; set; } = [];
}