using TravelBooking.Identity;
using TravelBooking.Models.Base;

namespace TravelBooking.Models
{
    public class Booking : BaseEntity
    {
        public Guid TourBusId { get; set; }

        public TourBus TourBus { get; set; } = null!;

        public Guid TouristId { get; set; }

        public Tourist Tourist { get; set; } = null!;

        public int SeatNumber { get; set; }

        public string CreatedByUserId { get; set; } = string.Empty;

        public ApplicationUser CreatedByUser { get; set; } = null!;
    }
}
