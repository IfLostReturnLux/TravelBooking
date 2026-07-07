using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TravelBooking.Models;

namespace TravelBooking.Data.Configurations;

public class BusTypeConfiguration : BaseEntityConfiguration<BusType>
{
    public override void Configure(EntityTypeBuilder<BusType> builder)
    {
        base.Configure(builder);

        builder.ToTable("BusTypes");

        builder.Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(150);

        builder.HasIndex(x => x.Name)
            .IsUnique();

        builder.Property(x => x.SeatCount)
            .IsRequired();

        builder.Property(x => x.SeatLayoutJson)
            .HasColumnType("jsonb");
    }
}