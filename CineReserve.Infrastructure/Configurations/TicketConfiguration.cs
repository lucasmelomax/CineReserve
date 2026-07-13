
using CineReserve.Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CineReserve.Infrastructure.Configurations
{
    public class TicketConfiguration : IEntityTypeConfiguration<Ticket>
    {
        public void Configure(EntityTypeBuilder<Ticket> builder)
        {
            builder.ToTable("tickets");

            builder.HasKey(t => t.Id);

            builder.Property(t => t.Price)
                .HasColumnType("decimal(10,2)")
                .IsRequired();

            builder.Property(t => t.Type)
                .HasConversion<string>()
                .IsRequired();

            builder.HasOne(t => t.Session)
                .WithMany()
                .HasForeignKey(t => t.SessionId);

            builder.HasOne(t => t.Order)
                .WithMany(o => o.Tickets)
                .HasForeignKey(t => t.OrderId);

            builder.HasIndex(t => t.SeatId)
                .IsUnique();
        }
    }
}
