namespace TravelBooking.Application.ViewModels.Bus;

public class BusSeatMapViewModel
{
    public Guid TourBusId { get; set; }

    public Guid TourId { get; set; }

    public string TourName { get; set; } = "";

    public DateOnly TourDate { get; set; }

    public string BusName { get; set; } = "";

    public string BusTypeName { get; set; } = "";

    public string? CarrierName { get; set; }

    public string? DriverName { get; set; }

    public string? DriverPhone { get; set; }

    public string? SecondDriverName { get; set; }

    public string? SecondDriverPhone { get; set; }

    public string? GuideName { get; set; }

    public string? GuidePhone { get; set; }

    public string? SecondGuideName { get; set; }

    public string? SecondGuidePhone { get; set; }

    public string? Notes { get; set; }

    public int SeatCount { get; set; }

    public List<SeatViewModel> Seats { get; set; } = [];

    public EditTourBusViewModel EditBus { get; set; } = new();
}
