using TravelBooking.Models.Base;

namespace TravelBooking.Models
{
    public class Tourist : BaseEntity
    {
        public string FullName { get; set; } = string.Empty;

        public string? Phone { get; set; }

        public string? Comment { get; set; }

        public Guid OrganizationId { get; set; }

        public Organization Organization { get; set; } = null!;

        public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
    }
}
