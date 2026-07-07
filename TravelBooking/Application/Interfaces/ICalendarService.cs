using TravelBooking.Application.ViewModels.Calendar;

namespace TravelBooking.Application.Interfaces;

public interface ICalendarService
{
    Task<TourCalendarViewModel> GetCalendarAsync(int year);
}