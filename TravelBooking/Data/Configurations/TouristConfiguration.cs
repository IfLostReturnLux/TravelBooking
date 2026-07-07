using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TravelBooking.Models;

namespace TravelBooking.Data.Configurations;

public class TouristConfiguration : BaseEntityConfiguration<Tourist>
{
    public override void Configure(EntityTypeBuilder<Tourist> builder)
    {
        base.Configure(builder);

        builder.ToTable("Tourists");

        builder.Property(x => x.FullName)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(x => x.Phone)
            .HasMaxLength(30);

        builder.HasIndex(x => x.FullName);

        builder.HasOne(x => x.Organization)
            .WithMany(x => x.Tourists)
            .HasForeignKey(x => x.OrganizationId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}