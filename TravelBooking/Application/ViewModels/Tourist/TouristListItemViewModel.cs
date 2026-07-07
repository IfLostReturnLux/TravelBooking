namespace TravelBooking.Application.ViewModels.Tourist;

public class TouristListItemViewModel
{
    public Guid Id { get; set; }

    public string FullName { get; set; } = "";

    public string? Phone { get; set; }

    public string? OrganizationName { get; set; }
}