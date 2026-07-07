using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TravelBooking.Models;

namespace TravelBooking.Data.Configurations;

public class TourBusConfiguration : BaseEntityConfiguration<TourBus>
{
    public override void Configure(EntityTypeBuilder<TourBus> builder)
    {
        base.Configure(builder);

        builder.ToTable("TourBuses");

        builder.Property(x => x.DriverName)
            .HasMaxLength(150);

        builder.Property(x => x.DriverPhone)
            .HasMaxLength(30);

        builder.Property(x => x.SecondDriverName)
            .HasMaxLength(150);

        builder.Property(x => x.SecondDriverPhone)
            .HasMaxLength(30);

        builder.Property(x => x.CarrierName)
            .HasMaxLength(200);

        builder.Property(x => x.GuideName)
            .HasMaxLength(150);

        builder.Property(x => x.GuidePhone)
            .HasMaxLength(30);

        builder.Property(x => x.SecondGuideName)
            .HasMaxLength(150);

        builder.Property(x => x.SecondGuidePhone)
            .HasMaxLength(30);

        builder.Property(x => x.Notes)
            .HasMaxLength(1000);

        builder.HasOne(x => x.Tour)
            .WithMany(x => x.TourBuses)
            .HasForeignKey(x => x.TourId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Bus)
            .WithMany(x => x.TourBuses)
            .HasForeignKey(x => x.BusId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new { x.TourId, x.BusId })
            .IsUnique();
    }
}
