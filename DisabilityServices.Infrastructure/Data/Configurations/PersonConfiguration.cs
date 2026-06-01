using DisabilityServices.Core.Entities;
using DisabilityServices.Infrastructure.Services;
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
    public class PersonConfiguration : IEntityTypeConfiguration<Person>
    {
        public void Configure(EntityTypeBuilder<Person> builder)
        {
            builder.ToTable("Persons");

            // Configure encrypted fields
            builder.Property(e => e.IdentityNumber)
                .HasConversion(
                    v => EncryptionHelper.Encrypt(v),
                    v => EncryptionHelper.Decrypt(v))
                .HasMaxLength(200); // Encrypted data will be longer

            builder.Property(e => e.PhoneNumber)
                .HasConversion(
                    v => EncryptionHelper.Encrypt(v),
                    v => EncryptionHelper.Decrypt(v))
                .HasMaxLength(200);

            builder.Property(e => e.Email)
                .HasConversion(
                    v => EncryptionHelper.Encrypt(v),
                    v => EncryptionHelper.Decrypt(v))
                .HasMaxLength(200);

            builder.Property(e => e.Address)
                .HasConversion(
                    v => EncryptionHelper.Encrypt(v),
                    v => EncryptionHelper.Decrypt(v))
                .HasMaxLength(1000);

            // Configure JSON fields
            builder.Property(e => e.EmergencyContact)
                .HasColumnType("nvarchar(max)");

            // Relationships
            builder.HasMany(p => p.DisabilityProfiles)
                .WithOne(dp => dp.Person)
                .HasForeignKey(dp => dp.PersonId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(p => p.Cases)
                .WithOne(c => c.Person)
                .HasForeignKey(c => c.PersonId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(p => p.Assessments)
                .WithOne(a => a.Person)
                .HasForeignKey(a => a.PersonId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(p => p.DataPermissions)
                .WithOne(dp => dp.Person)
                .HasForeignKey(dp => dp.PersonId)
                .OnDelete(DeleteBehavior.Cascade);

            // Worker assignment
            builder.HasOne(p => p.AssignedWorker)
                .WithMany(u => u.AssignedPersons)
                .HasForeignKey(p => p.AssignedWorkerId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(p => p.AssignedWorkerId);
        }
    }
}
