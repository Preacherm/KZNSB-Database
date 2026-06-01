using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using DisabilityServices.Core.Entities;

namespace DisabilityServices.Infrastructure.Data.Configurations
{
    public class VisitConfiguration : IEntityTypeConfiguration<Visit>
    {
        public void Configure(EntityTypeBuilder<Visit> builder)
        {
            builder.ToTable("Visits");

            builder.Property(v => v.Status)
                .IsRequired()
                .HasConversion<string>();

            builder.Property(v => v.NextAction)
                .IsRequired()
                .HasConversion<string>();

            builder.Property(v => v.Location)
                .HasMaxLength(500);

            builder.Property(v => v.AssessmentNotes)
                .HasMaxLength(2000);

            builder.Property(v => v.Results)
                .HasMaxLength(2000);

            builder.Property(v => v.ReferralNotes)
                .HasMaxLength(1000);

            // Relationships
            builder.HasOne(v => v.Person)
                .WithMany(p => p.Visits)
                .HasForeignKey(v => v.PersonId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(v => v.Case)
                .WithMany(c => c.Visits)
                .HasForeignKey(v => v.CaseId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(v => v.Service)
                .WithMany()
                .HasForeignKey(v => v.ServiceId)
                .OnDelete(DeleteBehavior.SetNull);

            builder.HasOne(v => v.ServiceType)
                .WithMany()
                .HasForeignKey(v => v.ServiceTypeId)
                .OnDelete(DeleteBehavior.SetNull);

            builder.HasOne(v => v.ServiceReferral)
                .WithMany()
                .HasForeignKey(v => v.ServiceReferralId)
                .OnDelete(DeleteBehavior.SetNull);

            // Indexes
            builder.HasIndex(v => v.PersonId);
            builder.HasIndex(v => v.CaseId);
            builder.HasIndex(v => v.VisitDate);
            builder.HasIndex(v => v.Status);
        }
    }
}
