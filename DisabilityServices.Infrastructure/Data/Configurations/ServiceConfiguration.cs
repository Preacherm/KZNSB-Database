using DisabilityServices.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace DisabilityServices.Infrastructure.Data.Configurations
{
    public class ServiceConfiguration : IEntityTypeConfiguration<Service>
    {
        public void Configure(EntityTypeBuilder<Service> builder)
        {
            // Table configuration
            builder.ToTable("Services");

            // Primary key
            builder.HasKey(e => e.Id);

            // Properties
            builder.Property(e => e.Name)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(e => e.Description)
                .HasMaxLength(1000);

            builder.Property(e => e.Duration)
                .HasMaxLength(100);

            builder.Property(e => e.Location)
                .HasMaxLength(500);

            builder.Property(e => e.Requirements)
                .HasMaxLength(1000);

            builder.Property(e => e.ContactPerson)
                .HasMaxLength(200);

            builder.Property(e => e.ContactPhone)
                .HasMaxLength(15);

            builder.Property(e => e.ContactEmail)
                .HasMaxLength(100);

            builder.Property(e => e.Address)
                .HasMaxLength(500);

            builder.Property(e => e.GeographicCoverageJson)
                .HasMaxLength(2000);

            builder.Property(e => e.EligibilityCriteriaJson)
                .HasMaxLength(2000);

            builder.Property(e => e.ContactInfoJson)
                .HasMaxLength(2000);

            // Decimal precision for Cost
            builder.Property(e => e.Cost)
                .HasPrecision(18, 2);

            // Default values
            builder.Property(e => e.IsActive)
                .HasDefaultValue(true);

            builder.Property(e => e.MaxWaitingTime)
                .HasDefaultValue(30);

            builder.Property(e => e.CurrentWaitingList)
                .HasDefaultValue(0);

            // Relationships
            builder.HasOne(e => e.Category)
                .WithMany(c => c.Services)
                .HasForeignKey(e => e.CategoryId)
                .OnDelete(DeleteBehavior.SetNull);

            builder.HasOne(e => e.ProviderOrganization)
                .WithMany(o => o.Services)
                .HasForeignKey(e => e.ProviderOrganizationId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(e => e.ServiceReferrals)
                .WithOne(sr => sr.Service)
                .HasForeignKey(sr => sr.ServiceId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(e => e.ServiceEligibilities)
                .WithOne(se => se.Service)
                .HasForeignKey(se => se.ServiceId)
                .OnDelete(DeleteBehavior.Cascade);

            // Indexes for better performance
            builder.HasIndex(e => e.Name);
            builder.HasIndex(e => e.ServiceTypeId);
            builder.HasIndex(e => e.IsActive);
            builder.HasIndex(e => e.ProviderOrganizationId);
            builder.HasIndex(e => e.CategoryId);

            // Composite indexes
            builder.HasIndex(e => new { e.IsActive, e.ServiceTypeId });
            builder.HasIndex(e => new { e.ProviderOrganizationId, e.IsActive });
        }
    }
}
