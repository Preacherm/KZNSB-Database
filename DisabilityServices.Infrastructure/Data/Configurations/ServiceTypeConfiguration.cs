using DisabilityServices.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DisabilityServices.Infrastructure.Data.Configurations
{
    public class ServiceTypeConfiguration : IEntityTypeConfiguration<ServiceType>
    {
        public void Configure(EntityTypeBuilder<ServiceType> builder)
        {
            builder.ToTable("ServiceTypes");

            builder.HasKey(e => e.Id);

            builder.Property(e => e.Name)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(e => e.Description)
                .HasMaxLength(1000);

            builder.Property(e => e.Icon)
                .HasMaxLength(50);

            builder.Property(e => e.Color)
                .HasMaxLength(7);

            builder.Property(e => e.IsActive)
                .HasDefaultValue(true);

            // Indexes
            builder.HasIndex(e => e.Name).IsUnique();
            builder.HasIndex(e => e.DisplayOrder);
            builder.HasIndex(e => e.IsActive);

            // Relationships
            builder.HasMany(e => e.Categories)
                .WithOne(c => c.ServiceType)
                .HasForeignKey(c => c.ServiceTypeId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(e => e.Services)
                .WithOne(s => s.ServiceType)
                .HasForeignKey(s => s.ServiceTypeId)
                .OnDelete(DeleteBehavior.SetNull);
        }
    }
}
