namespace TravelBooking.Application.ViewModels.Tour;

public class TourDetailsViewModel
{
    public Guid Id { get; set; }

    public string Name { get; set; } = "";

    public DateOnly Date { get; set; }

    public List<TourBusViewModel> Buses { get; set; } = [];

    public TourAddBusViewModel AddBus { get; set; } = new();
}
