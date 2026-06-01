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
    public class DisabilityProfileConfiguration : IEntityTypeConfiguration<DisabilityProfile>
    {
        public void Configure(EntityTypeBuilder<DisabilityProfile> builder)
        {
            builder.ToTable("DisabilityProfiles");

            builder.Property(dp => dp.DisabilityType)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(dp => dp.Severity)
                .IsRequired()
                .HasConversion<string>();

            builder.Property(dp => dp.DiagnosedBy)
                .HasMaxLength(200);

            builder.Property(dp => dp.Description)
                .HasMaxLength(1000);

            // Configure JSON fields
            builder.Property(dp => dp.FunctionalLimitations)
                .HasColumnType("nvarchar(max)");

            builder.Property(dp => dp.AssistiveDevices)
                .HasColumnType("nvarchar(max)");

            builder.HasOne(dp => dp.Person)
                .WithMany(p => p.DisabilityProfiles)
                .HasForeignKey(dp => dp.PersonId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
