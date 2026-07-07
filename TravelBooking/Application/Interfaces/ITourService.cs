using TravelBooking.Application.ViewModels.Tour;

namespace TravelBooking.Application.Interfaces;

public interface ITourService
{
    Task<TourMonthViewModel> GetMonthAsync(int year, int month);

    Task<TourDetailsViewModel> GetDetailsAsync(Guid tourId);

    Task<Guid> CreateAsync(TourCreateViewModel model);

    Task<Guid> AddBusAsync(TourAddBusViewModel model);

    Task RemoveBusAsync(Guid tourBusId);
}
