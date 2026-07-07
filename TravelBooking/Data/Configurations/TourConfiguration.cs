using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TravelBooking.Models;

namespace TravelBooking.Data.Configurations;

public class TourConfiguration : BaseEntityConfiguration<Tour>
{
    public override void Configure(EntityTypeBuilder<Tour> builder)
    {
        base.Configure(builder);

        builder.ToTable("Tours");

        builder.Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.HasIndex(x => x.Date);

        builder.Property(x => x.Status)
            .HasConversion<int>();

        builder.HasMany(x => x.TourBuses)
            .WithOne(x => x.Tour)
            .HasForeignKey(x => x.TourId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}