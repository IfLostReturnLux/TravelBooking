using Microsoft.AspNetCore.Identity;
using TravelBooking.Models;

namespace TravelBooking.Identity;

public class ApplicationUser : IdentityUser
{
    public string FullName { get; set; } = string.Empty;

    public string DisplayName => FullName;

    public bool IsActive { get; set; } = true;

    public Guid? OrganizationId { get; set; }

    public Organization? Organization { get; set; }

    public ICollection<Booking> CreatedBookings { get; set; } = new List<Booking>();

}