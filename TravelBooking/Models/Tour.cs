using TravelBooking.Models.Base;
using TravelBooking.Models.Enums;

namespace TravelBooking.Models
{
    public class Tour : BaseEntity
    {
        public string Name { get; set; } = string.Empty;

        public DateOnly Date { get; set; }

        public TourStatus Status { get; set; } = TourStatus.Draft;

        public string? Comment { get; set; }

        public ICollection<TourBus> TourBuses { get; set; } = new List<TourBus>();
    }
}
