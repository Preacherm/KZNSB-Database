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
    public class AuditLogConfiguration : IEntityTypeConfiguration<AuditLog>
    {
        public void Configure(EntityTypeBuilder<AuditLog> builder)
        {
            builder.ToTable("AuditLogs");

            // Primary key
            builder.HasKey(a => a.Id);

            // Required properties
            builder.Property(a => a.Action)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(a => a.TableName)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(a => a.Timestamp)
                .IsRequired()
                .HasDefaultValueSql("GETUTCDATE()");

            // Optional properties
            builder.Property(a => a.EntityId)
                .IsRequired(false);

            builder.Property(a => a.RecordId)
                .IsRequired(false);

            builder.Property(a => a.UserId)
                .IsRequired(false);

            builder.Property(a => a.PersonId)
                .IsRequired(false);

            builder.Property(a => a.UserName)
                .HasMaxLength(100)
                .IsRequired(false);

            builder.Property(a => a.Details)
                .IsRequired(false);

            builder.Property(a => a.EntityType)
                .HasMaxLength(100)
                .IsRequired(false);

            // JSON/Large text fields
            builder.Property(a => a.OldValues)
                .HasColumnType("nvarchar(max)")
                .IsRequired(false);

            builder.Property(a => a.NewValues)
                .HasColumnType("nvarchar(max)")
                .IsRequired(false);

            // Network/Browser information
            builder.Property(a => a.IpAddress)
                .HasMaxLength(45)
                .IsRequired(false);

            builder.Property(a => a.UserAgent)
                .HasMaxLength(500)
                .IsRequired(false);

            builder.Property(a => a.OrganizationId)
                .IsRequired(false);

            // Relationships
            builder.HasOne(a => a.User)
                .WithMany()
                .HasForeignKey(a => a.UserId)
                .OnDelete(DeleteBehavior.SetNull)
                .IsRequired(false);

            builder.HasOne(a => a.Person)
                .WithMany()
                .HasForeignKey(a => a.PersonId)
                .OnDelete(DeleteBehavior.SetNull)
                .IsRequired(false);

            // Indexes for performance
            builder.HasIndex(a => a.TableName)
                .HasDatabaseName("IX_AuditLogs_TableName");

            builder.HasIndex(a => a.Action)
                .HasDatabaseName("IX_AuditLogs_Action");

            builder.HasIndex(a => a.Timestamp)
                .HasDatabaseName("IX_AuditLogs_Timestamp");

            builder.HasIndex(a => a.UserId)
                .HasDatabaseName("IX_AuditLogs_UserId");

            builder.HasIndex(a => a.PersonId)
                .HasDatabaseName("IX_AuditLogs_PersonId");

            builder.HasIndex(a => new { a.TableName, a.EntityId })
                .HasDatabaseName("IX_AuditLogs_TableName_EntityId");

            builder.HasIndex(a => new { a.TableName, a.RecordId })
                .HasDatabaseName("IX_AuditLogs_TableName_RecordId");
        }
    }
}