using BookingSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BookingSystem.Infrastructure.Configurations;

public class BookingConfiguration : IEntityTypeConfiguration<Booking>
{
    public void Configure(EntityTypeBuilder<Booking> builder)
    {
        builder.ToTable("Bookings", tableBuilder =>
        {
            tableBuilder.HasCheckConstraint(
                "CK_Bookings_EndAtUtc_After_StartAtUtc",
                "\"EndAtUtc\" > \"StartAtUtc\"");

            tableBuilder.HasCheckConstraint(
                "CK_Bookings_TotalPrice_NonNegative",
                "\"TotalPrice\" >= 0");
        });

        builder.HasKey(x => x.Id);

        builder.Property(x => x.StartAtUtc)
            .IsRequired();

        builder.Property(x => x.EndAtUtc)
            .IsRequired();

        builder.Property(x => x.TotalPrice)
            .IsRequired()
            .HasPrecision(12, 2);

        builder.Property(x => x.Status)
            .IsRequired();

        builder.Property(x => x.CreatedAtUtc)
            .IsRequired();

        builder.Property(x => x.UpdatedAtUtc);

        builder.HasIndex(x => x.UserId);

        builder.HasIndex(x => x.RoomId);

        builder.HasIndex(x => x.Status);

        builder.HasIndex(x => new { x.RoomId, x.StartAtUtc, x.EndAtUtc });

        builder.HasOne(x => x.User)
            .WithMany(x => x.Bookings)
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Room)
            .WithMany(x => x.Bookings)
            .HasForeignKey(x => x.RoomId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}