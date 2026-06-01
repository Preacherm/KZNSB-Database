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
    public class ServiceReferralConfiguration : IEntityTypeConfiguration<ServiceReferral>
    {
        public void Configure(EntityTypeBuilder<ServiceReferral> builder)
        {
            builder.ToTable("ServiceReferrals");

            builder.Property(sr => sr.Status)
                .IsRequired()
                .HasConversion<string>();

            builder.Property(sr => sr.Urgency)
                .IsRequired()
                .HasConversion<string>();

            builder.Property(sr => sr.Notes)
                .HasMaxLength(1000);

            builder.Property(sr => sr.Outcome)
                .HasMaxLength(1000);

            // Relationships
            builder.HasOne(sr => sr.Case)
                .WithMany(c => c.ServiceReferrals)
                .HasForeignKey(sr => sr.CaseId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(sr => sr.Service)
                .WithMany(s => s.ServiceReferrals)
                .HasForeignKey(sr => sr.ServiceId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(sr => sr.ReferringUser)
                .WithMany()
                .HasForeignKey(sr => sr.ReferringUserId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(sr => sr.ReferringOrganization)
                .WithMany()
                .HasForeignKey(sr => sr.ReferringOrganizationId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(sr => sr.ReceivingOrganization)
                .WithMany()
                .HasForeignKey(sr => sr.ReceivingOrganizationId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
