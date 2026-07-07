using TravelBooking.Application.ViewModels.Tourist;

namespace TravelBooking.Application.Interfaces;

public interface ITouristService
{
    Task<List<TouristListItemViewModel>> SearchAsync(string query);
}