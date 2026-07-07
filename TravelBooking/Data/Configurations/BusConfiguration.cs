using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TravelBooking.Models;

namespace TravelBooking.Data.Configurations;

public class BusConfiguration : BaseEntityConfiguration<Bus>
{
    public override void Configure(EntityTypeBuilder<Bus> builder)
    {
        base.Configure(builder);

        builder.ToTable("Buses");

        builder.Property(x => x.RegistrationNumber)
            .IsRequired()
            .HasMaxLength(20);

        builder.HasIndex(x => x.RegistrationNumber)
            .IsUnique();

        builder.Property(x => x.GarageNumber)
            .HasMaxLength(50);

        builder.Property(x => x.IsActive)
            .HasDefaultValue(true);

        builder.HasOne(x => x.BusType)
            .WithMany(x => x.Buses)
            .HasForeignKey(x => x.BusTypeId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}