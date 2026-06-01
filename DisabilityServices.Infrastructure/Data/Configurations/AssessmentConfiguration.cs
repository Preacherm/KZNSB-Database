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
    public class AssessmentConfiguration : IEntityTypeConfiguration<Assessment>
    {
        public void Configure(EntityTypeBuilder<Assessment> builder)
        {
            builder.ToTable("Assessments");

            builder.Property(a => a.AssessmentType)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(a => a.Findings)
                .HasMaxLength(2000);

            builder.Property(a => a.Recommendations)
                .HasMaxLength(2000);

            // Configure JSON field for Score
            builder.Property(a => a.ScoreJson)
                .HasColumnType("nvarchar(max)");

            // Relationships
            builder.HasOne(a => a.Person)
                .WithMany(p => p.Assessments)
                .HasForeignKey(a => a.PersonId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(a => a.Case)
                .WithMany(c => c.Assessments)
                .HasForeignKey(a => a.CaseId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(a => a.ConductedBy)
                .WithMany()
                .HasForeignKey(a => a.ConductedById)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
