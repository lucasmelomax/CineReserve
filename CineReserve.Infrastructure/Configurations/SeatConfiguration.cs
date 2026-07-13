
using CineReserve.Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CineReserve.Infrastructure.Configurations
{
    public class SeatConfiguration : IEntityTypeConfiguration<Seat>
    {
        public void Configure(EntityTypeBuilder<Seat> builder)
        {
            builder.ToTable("seats");

            builder.HasKey(s => s.Id);

            builder.Property(s => s.Row)
            .HasMaxLength(5)
            .IsRequired();

            builder.Property(s => s.Number)
                .IsRequired();

            builder.Property(s => s.IsReserved)
                .IsRequired();

            builder.HasIndex(s => new { s.SessionId, s.Row, s.Number })
                .IsUnique();

        }
    }
}
