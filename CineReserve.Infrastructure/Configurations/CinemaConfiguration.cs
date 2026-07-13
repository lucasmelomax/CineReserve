
using CineReserve.Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CineReserve.Infrastructure.Configurations
{
    public class CinemaConfiguration : IEntityTypeConfiguration<Cinema>
    {
        public void Configure(EntityTypeBuilder<Cinema> builder)
        {
            builder.ToTable("cinemas");

            builder.HasKey(c => c.Id);

            builder.Property(c => c.Name)
                .IsRequired()
                .HasMaxLength(150);

            builder.Property(c => c.City)
                .IsRequired()
                .HasMaxLength(100);

            builder.HasMany(c => c.Rooms)
                .WithOne(r => r.Cinema)
                .HasForeignKey(r => r.CinemaId);
        }
    }
}
