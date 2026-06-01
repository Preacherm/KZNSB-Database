using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using DisabilityServices.Core.Entities;
using System.Text.Json;

namespace DisabilityServices.Infrastructure.Data.Configurations
{
    public class CaseConfiguration : IEntityTypeConfiguration<Case>
    {
        public void Configure(EntityTypeBuilder<Case> builder)
        {
            builder.ToTable("Cases");

            builder.Property(c => c.Status)
                .IsRequired()
                .HasConversion<string>();

            builder.Property(c => c.Priority)
                .IsRequired()
                .HasConversion<string>();

            builder.Property(c => c.CaseSummary)
                .HasMaxLength(2000);

            // Configure JSON field for Goals
            builder.Property(c => c.Goals)
                .HasColumnType("nvarchar(max)");

            // Relationships
            builder.HasOne(c => c.Person)
                .WithMany(p => p.Cases)
                .HasForeignKey(c => c.PersonId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(c => c.PrimaryWorker)
                .WithMany(u => u.AssignedCases)
                .HasForeignKey(c => c.PrimaryWorkerId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(c => c.Organization)
                .WithMany()
                .HasForeignKey(c => c.OrganizationId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(c => c.ServiceReferrals)
                .WithOne(r => r.Case)
                .HasForeignKey(r => r.CaseId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(c => c.Assessments)
                .WithOne(a => a.Case)
                .HasForeignKey(a => a.CaseId)
                .OnDelete(DeleteBehavior.SetNull);

            builder.HasMany(c => c.CaseNotes)
                .WithOne(n => n.Case)
                .HasForeignKey(n => n.CaseId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
