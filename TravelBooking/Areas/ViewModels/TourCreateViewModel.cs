namespace TravelBooking.Areas.Admin.ViewModels;

public class TourCreateViewModel
{
    public string Name { get; set; } = "";

    public DateOnly Date { get; set; }

    public List<Guid> BusIds { get; set; } = [];
}