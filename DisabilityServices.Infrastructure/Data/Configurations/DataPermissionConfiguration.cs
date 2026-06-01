using DisabilityServices.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DisabilityServices.Infrastructure.Data.Configurations
{
    public class DataPermissionConfiguration : IEntityTypeConfiguration<DataPermission>
    {
        public void Configure(EntityTypeBuilder<DataPermission> builder)
        {
            builder.ToTable("DataPermissions");

            // Store enum as string (e.g., "Read", "Write", etc.)
            builder.Property(dp => dp.PermissionType)
                   .IsRequired()
                   .HasConversion<string>()
                   .HasMaxLength(50);

            // Big enough for CSV or future expansion
            builder.Property(dp => dp.DataCategories)
                   .IsRequired()
                   .HasColumnType("nvarchar(max)");

            // JSON-ish filters
            builder.Property(dp => dp.Conditions)
                   .HasColumnType("nvarchar(max)");

            // --- Relationships ---
            builder.HasOne(dp => dp.Person)
                   .WithMany(p => p.DataPermissions)
                   .HasForeignKey(dp => dp.PersonId)
                   .OnDelete(DeleteBehavior.Cascade); // or Restrict if you prefer

            builder.HasOne(dp => dp.Organization)
                   .WithMany()
                   .HasForeignKey(dp => dp.OrganizationId)
                   .OnDelete(DeleteBehavior.SetNull);

            // Entity says [Required] Guid => required FK
            builder.HasOne(dp => dp.User)
                   .WithMany()
                   .HasForeignKey(dp => dp.UserId)
                   .IsRequired()
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(dp => dp.GrantedByUser)
                   .WithMany()
                   .HasForeignKey(dp => dp.GrantedByUserId)
                   .IsRequired(false)
                   .OnDelete(DeleteBehavior.Restrict);

            // --- Indexes for common queries ---
            builder.HasIndex(dp => dp.UserId);
            builder.HasIndex(dp => dp.IsActive);
            builder.HasIndex(dp => dp.ExpiryDate);
            builder.HasIndex(dp => new { dp.EntityId, dp.EntityType });

            // Prevent duplicate ACTIVE grants for same user/resource/scope
            builder.HasIndex(dp => new { dp.UserId, dp.EntityType, dp.EntityId, dp.Permission, dp.PermissionType })
                   .IsUnique()
                   .HasFilter("[IsActive] = 1");
        }
    }
}
