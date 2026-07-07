using TravelBooking.Models.Base;

namespace TravelBooking.Models
{
    public class Bus : BaseEntity
    {
        public string RegistrationNumber { get; set; } = string.Empty;

        public string? GarageNumber { get; set; }

        public bool IsActive { get; set; } = true;

        public Guid BusTypeId { get; set; }

        public BusType BusType { get; set; } = null!;

        public ICollection<TourBus> TourBuses { get; set; } = new List<TourBus>();
    }
}
