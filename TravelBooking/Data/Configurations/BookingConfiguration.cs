using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TravelBooking.Models;

namespace TravelBooking.Data.Configurations;

public class BookingConfiguration : BaseEntityConfiguration<Booking>
{
    public override void Configure(EntityTypeBuilder<Booking> builder)
    {
        base.Configure(builder);

        builder.ToTable("Bookings");

        builder.Property(x => x.SeatNumber)
            .IsRequired();

        builder.Property(x => x.CreatedByUserId)
            .IsRequired()
            .HasMaxLength(450);

        builder.HasOne(x => x.TourBus)
            .WithMany(x => x.Bookings)
            .HasForeignKey(x => x.TourBusId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Tourist)
            .WithMany(x => x.Bookings)
            .HasForeignKey(x => x.TouristId)
            .OnDelete(DeleteBehavior.Restrict);

        // КРИТИЧЕСКАЯ ЗАЩИТА ОТ ДВОЙНОГО БРОНИРОВАНИЯ
        builder.HasIndex(x => new { x.TourBusId, x.SeatNumber })
            .IsUnique();

        builder.Property(x => x.RowVersion)
            .IsRowVersion();
    }
}