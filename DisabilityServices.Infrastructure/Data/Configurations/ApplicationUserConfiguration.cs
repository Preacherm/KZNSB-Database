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
    public class ApplicationUserConfiguration : IEntityTypeConfiguration<ApplicationUser>
    {
        public void Configure(EntityTypeBuilder<ApplicationUser> builder)
        {
            builder.ToTable("AspNetUsers");

            builder.Property(u => u.FirstName)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(u => u.LastName)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(u => u.IdNumber)
                .HasMaxLength(13);

            builder.Property(u => u.DateOfBirth);

            builder.Property(u => u.Gender)
                .HasConversion<string>()
                .HasMaxLength(20);

            builder.HasOne(u => u.Organization)
                .WithMany(o => o.Users)
                .HasForeignKey(u => u.OrganizationId)
                .OnDelete(DeleteBehavior.SetNull);

            builder.HasMany(u => u.AssignedCases)
                .WithOne(c => c.PrimaryWorker)
                .HasForeignKey(c => c.PrimaryWorkerId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
