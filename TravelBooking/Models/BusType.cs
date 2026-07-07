using TravelBooking.Models.Base;

namespace TravelBooking.Models
{
    public class BusType : BaseEntity
    {
        public string Name { get; set; } = string.Empty;

        public int SeatCount { get; set; }

        public string? SeatLayoutJson { get; set; }

        public ICollection<Bus> Buses { get; set; } = new List<Bus>();
    }
}
