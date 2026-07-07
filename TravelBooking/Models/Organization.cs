using TravelBooking.Identity;
using TravelBooking.Models.Base;

namespace TravelBooking.Models
{
    public class Organization : BaseEntity
    {
        public string Name { get; set; } = string.Empty;

        public string? Phone { get; set; }

        public string? Email { get; set; }

        public string? Comment { get; set; }

        public ICollection<Tourist> Tourists { get; set; } = new List<Tourist>();
        public ICollection<ApplicationUser> Users
        {
            get;
            set;
        } = new List<ApplicationUser>();

    }
}
