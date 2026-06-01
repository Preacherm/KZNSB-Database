using DisabilityServices.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DisabilityServices.Infrastructure.Data.Configurations
{
    public class ServiceCategoryConfiguration : IEntityTypeConfiguration<ServiceCategory>
    {
        public void Configure(EntityTypeBuilder<ServiceCategory> builder)
        {
            builder.ToTable("ServiceCategories");

            builder.Property(sc => sc.Name)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(sc => sc.Description)
                .HasMaxLength(1000);

            builder.HasOne(sc => sc.ParentCategory)
                .WithMany(sc => sc.SubCategories)
                .HasForeignKey(sc => sc.ParentCategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            // Add additional configurations
            builder.Property(sc => sc.Icon)
                .HasMaxLength(50);

            builder.Property(sc => sc.Color)
                .HasMaxLength(7);

            builder.HasIndex(sc => new { sc.Name, sc.ServiceTypeId })
                .IsUnique();

            builder.HasIndex(sc => sc.DisplayOrder);

            builder.HasIndex(sc => sc.IsActive);

            builder.HasIndex(sc => sc.ServiceTypeId);
        }
    }
}