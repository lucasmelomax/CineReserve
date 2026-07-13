
using CineReserve.Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CineReserve.Infrastructure.Configurations
{
    public class UserConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.ToTable("users");

            builder.HasKey(u => u.Id);

            builder.Property(u => u.Email)
                .IsRequired()
                .HasMaxLength(150);

            builder.HasIndex(u => u.Email)
                .IsUnique();

            builder.HasMany(u => u.Orders)
                .WithOne()
                .HasForeignKey(o => o.UserId);

            builder.Property(x => x.PasswordHash)
            .IsRequired()
            .HasMaxLength(255);

            builder.Property(x => x.CreatedAt)
                .IsRequired();
        }
    }
}
