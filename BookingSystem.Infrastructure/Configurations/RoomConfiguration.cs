using BookingSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BookingSystem.Infrastructure.Configurations;

public class RoomConfiguration : IEntityTypeConfiguration<Room>
{
    public void Configure(EntityTypeBuilder<Room> builder)
    {
        builder.ToTable("Rooms", tableBuilder => 
        {
            tableBuilder.HasCheckConstraint(
                "CK_Rooms_Capacity_Positive",
                "\"Capacity\" > 0");

            tableBuilder.HasCheckConstraint(
                "CK_Rooms_PricePerHour_Positive",
                "\"PricePerHour\" > 0");
        });

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(x => x.Description)
            .IsRequired()
            .HasMaxLength(2000  );

        builder.Property(x => x.Capacity)
            .IsRequired();

        builder.Property(x => x.Location)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(x => x.PricePerHour)
            .IsRequired()
            .HasPrecision(10, 2);

        builder.Property(x => x.IsActive)
            .IsRequired();

        builder.Property(x => x.CreatedAtUtc)
            .IsRequired();
    }
}