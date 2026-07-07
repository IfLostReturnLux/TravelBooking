using TravelBooking.Models.Base;

namespace TravelBooking.Models
{
    public class TourBus : BaseEntity
    {
        public Guid TourId { get; set; }

        public Tour Tour { get; set; } = null!;

        public Guid BusId { get; set; }

        public Bus Bus { get; set; } = null!;

        public string? DriverName { get; set; }

        public string? DriverPhone { get; set; }

        public string? SecondDriverName { get; set; }

        public string? SecondDriverPhone { get; set; }

        public string? CarrierName { get; set; }

        public string? GuideName { get; set; }

        public string? GuidePhone { get; set; }

        public string? SecondGuideName { get; set; }

        public string? SecondGuidePhone { get; set; }

        public string? Notes { get; set; }

        public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
    }
}
