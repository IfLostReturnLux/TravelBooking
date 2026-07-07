using TravelBooking.Application.ViewModels.Bus;

namespace TravelBooking.Application.Interfaces;

public interface IBusService
{
    Task<BusSeatMapViewModel> GetSeatMapAsync(Guid tourBusId);

    Task UpdateTourBusAsync(EditTourBusViewModel model);
}
