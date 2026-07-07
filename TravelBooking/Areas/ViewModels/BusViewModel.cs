namespace TravelBooking.Areas.Admin.ViewModels;

public class BusViewModel
{
    public Guid Id { get; set; }

    public string RegistrationNumber { get; set; } = "";

    public Guid BusTypeId { get; set; }
}