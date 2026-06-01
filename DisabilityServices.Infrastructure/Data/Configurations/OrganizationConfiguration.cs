using DisabilityServices.Core.Entities;
using DisabilityServices.Core.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DisabilityServices.Infrastructure.Data.Configurations
{
    public class OrganizationConfiguration : IEntityTypeConfiguration<Organization>
    {
        public void Configure(EntityTypeBuilder<Organization> builder)
        {
            builder.ToTable("Organizations");

            // Primary key
            builder.HasKey(o => o.Id);

            // Name property
            builder.Property(o => o.Name)
                .IsRequired()
                .HasMaxLength(200); // Increased from 100 to match your configuration

            // Organization type as enum converted to string
            builder.Property(o => o.OrganizationType)
                .IsRequired()
                .HasConversion<string>()
                .HasMaxLength(50); // Add max length for enum string

            // Province as enum converted to string (FIXED)
            builder.Property(o => o.Province)
                .HasConversion<string>() // Store as string, not varchar(100)
                .HasMaxLength(50); // Reasonable length for enum string

            // Other string properties
            builder.Property(o => o.District)
                .HasMaxLength(100);

            builder.Property(o => o.Municipality)
                .HasMaxLength(100);

            builder.Property(o => o.RegistrationNumber)
                .HasMaxLength(50);

            // Audit fields
            builder.Property(o => o.IsActive)
                .IsRequired()
                .HasDefaultValue(true);

            builder.Property(o => o.CreatedAt)
                .IsRequired()
                .HasDefaultValueSql("GETUTCDATE()"); // SQL Server
                                                     // .HasDefaultValueSql("NOW()"); // Use this for PostgreSQL

            builder.Property(o => o.UpdatedAt)
                .IsRequired()
                .HasDefaultValueSql("GETUTCDATE()"); // SQL Server
                                                     // .HasDefaultValueSql("NOW()"); // Use this for PostgreSQL

            builder.Property(o => o.CreatedById)
                .IsRequired();

            // Indexes
            builder.HasIndex(o => o.RegistrationNumber)
                .IsUnique()
                .HasFilter("RegistrationNumber IS NOT NULL AND RegistrationNumber != ''");

            builder.HasIndex(o => o.Name)
                .HasDatabaseName("IX_Organizations_Name");

            builder.HasIndex(o => o.OrganizationType)
                .HasDatabaseName("IX_Organizations_OrganizationType");

            builder.HasIndex(o => o.Province)
                .HasDatabaseName("IX_Organizations_Province");

            builder.HasIndex(o => o.IsActive)
                .HasDatabaseName("IX_Organizations_IsActive");

            // Relationships
            builder.HasMany(o => o.Users)
                .WithOne(u => u.Organization)
                .HasForeignKey(u => u.OrganizationId)
                .OnDelete(DeleteBehavior.SetNull);

            builder.HasMany(o => o.Services)
                .WithOne(s => s.ProviderOrganization)
                .HasForeignKey(s => s.ProviderOrganizationId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}