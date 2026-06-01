using DisabilityServices.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DisabilityServices.Infrastructure.Data.Configurations
{
    public class CaseNoteConfiguration : IEntityTypeConfiguration<CaseNote>
    {
        public void Configure(EntityTypeBuilder<CaseNote> builder)
        {
            builder.ToTable("CaseNotes");

            builder.Property(cn => cn.Title)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(cn => cn.Content)
                .IsRequired()
                .HasMaxLength(5000);

            // Relationships
            builder.HasOne(cn => cn.Case)
                .WithMany(c => c.CaseNotes)
                .HasForeignKey(cn => cn.CaseId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(cn => cn.Author)
                .WithMany()
                .HasForeignKey(cn => cn.AuthorId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
