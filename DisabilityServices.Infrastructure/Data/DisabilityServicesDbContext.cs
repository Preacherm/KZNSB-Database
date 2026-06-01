using DisabilityServices.Core.Entities;
using DisabilityServices.Core.Enums;
using DisabilityServices.Infrastructure.Data.Configurations;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.IdentityModel.Tokens;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;
using static System.Formats.Asn1.AsnWriter;

namespace DisabilityServices.Infrastructure.Data
{
    public class DisabilityServicesDbContext : IdentityDbContext<ApplicationUser, Microsoft.AspNetCore.Identity.IdentityRole<Guid>, Guid>
    {
        public DisabilityServicesDbContext(DbContextOptions<DisabilityServicesDbContext> options)
            : base(options)
        {
        }

        // Core Entities
        public DbSet<Person> Persons { get; set; }
        public DbSet<Case> Cases { get; set; }
        public DbSet<Organization> Organizations { get; set; }


        public DbSet<Consent> Consents { get; set; }
        public DbSet<AuditLog> AuditLogs { get; set; }

        // Service Management
        public DbSet<ServiceType> ServiceTypes { get; set; }
        public DbSet<Service> Services { get; set; }
        public DbSet<ServiceCategory> ServiceCategories { get; set; }
        public DbSet<ServiceReferral> ServiceReferrals { get; set; }
        public DbSet<ServiceEligibility> ServiceEligibilities { get; set; }

        // Visit Management
        public DbSet<Visit> Visits { get; set; }

        // Assessment Management
        public DbSet<Assessment> Assessments { get; set; }
        public DbSet<AssessmentDocument> AssessmentDocuments { get; set; }
        public DbSet<AssessmentScore> AssessmentScores { get; set; }
        public DbSet<AssessmentTemplate> AssessmentTemplates { get; set; }
        public DbSet<AssessmentTemplateSection> AssessmentTemplateSections { get; set; }
        public DbSet<AssessmentTemplateQuestion> AssessmentTemplateQuestions { get; set; }

        // Case Notes & Documentation
        public DbSet<CaseNote> CaseNotes { get; set; }
        public DbSet<CaseNoteDocument> CaseNoteDocuments { get; set; }
        public DbSet<CaseNoteComment> CaseNoteComments { get; set; }
        public DbSet<CaseDocument> CaseDocuments { get; set; }
        public DbSet<CaseActivity> CaseActivities { get; set; }
        public DbSet<CaseParticipant> CaseParticipants { get; set; }
        public DbSet<InternalCaseReferral> InternalCaseReferrals { get; set; }
        public DbSet<UserNotification> UserNotifications { get; set; }


        public DbSet<DisabilityProfile> DisabilityProfiles { get; set; }
        // ServiceCategories is defined above in Service Management section
        public DbSet<DataPermission> DataPermissions { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Apply configurations
            builder.ApplyConfiguration(new OrganizationConfiguration());
            builder.ApplyConfiguration(new ApplicationUserConfiguration());
            builder.ApplyConfiguration(new PersonConfiguration());
            builder.ApplyConfiguration(new DisabilityProfileConfiguration());
            builder.ApplyConfiguration(new ServiceTypeConfiguration());
            builder.ApplyConfiguration(new ServiceConfiguration());
            builder.ApplyConfiguration(new ServiceCategoryConfiguration());
            builder.ApplyConfiguration(new CaseConfiguration());
            builder.ApplyConfiguration(new ServiceReferralConfiguration());
            builder.ApplyConfiguration(new AssessmentConfiguration());
            builder.ApplyConfiguration(new CaseNoteConfiguration());
            builder.ApplyConfiguration(new DataPermissionConfiguration());
            builder.ApplyConfiguration(new AuditLogConfiguration());
            builder.ApplyConfiguration(new VisitConfiguration());

            // Configure database indexes
            ConfigureDatabaseIndexes(builder);
        }

        private void ConfigureDatabaseIndexes(ModelBuilder builder)
        {
            // Configure Person entity
            builder.Entity<Person>(entity =>
            {
                entity.HasKey(p => p.Id);
                entity.HasIndex(p => p.IdentityNumber).IsUnique();
                entity.HasIndex(p => new { p.FirstName, p.LastName, p.DateOfBirth });

                entity.Property(p => p.FirstName).IsRequired().HasMaxLength(100);
                entity.Property(p => p.LastName).IsRequired().HasMaxLength(100);
                // Encrypted columns need larger sizes to hold ciphertext (IV + AES block + Base64).
                // PersonConfiguration already sets these to 200 via value converters,
                // but we must not override with smaller values here.
                entity.Property(p => p.Email).HasMaxLength(200);
                entity.Property(p => p.PhoneNumber).HasMaxLength(200);
                entity.Property(p => p.IdentityNumber).IsRequired().HasMaxLength(200);

                // Configure encrypted properties
                entity.Property(p => p.EncryptedPersonalData).HasColumnType("nvarchar(max)");

                entity.HasMany(p => p.Cases)
                    .WithOne(c => c.Person)
                    .HasForeignKey(c => c.PersonId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasMany(p => p.Consents)
                    .WithOne(c => c.Person)
                    .HasForeignKey(c => c.PersonId)
                    .OnDelete(DeleteBehavior.Cascade);

                // Change Cases relationship to Restrict
                entity.HasMany(p => p.Cases)
                    .WithOne(c => c.Person)
                    .HasForeignKey(c => c.PersonId)
                    .OnDelete(DeleteBehavior.Restrict);

                // Explicit audit relationships (required with multiple FK to ApplicationUser)
                entity.HasOne(p => p.CreatedBy)
                    .WithMany()
                    .HasForeignKey(p => p.CreatedById)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(p => p.UpdatedBy)
                    .WithMany()
                    .HasForeignKey(p => p.UpdatedById)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // Configure Case entity
            builder.Entity<Case>(entity =>
            {
                entity.HasKey(c => c.Id);
                entity.HasIndex(c => c.CaseNumber).IsUnique();
                entity.HasIndex(c => new { c.Status, c.CreatedAt });
                entity.HasIndex(c => c.PrimaryWorkerId); // Changed from AssignedSocialWorkerId to PrimaryWorkerId

                entity.Property(c => c.CaseNumber).IsRequired().HasMaxLength(50);
                entity.Property(c => c.Title).IsRequired().HasMaxLength(200);
                entity.Property(c => c.Description).HasMaxLength(2000);

                entity.HasOne(c => c.Person)
                    .WithMany(p => p.Cases)
                    .HasForeignKey(c => c.PersonId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(c => c.PrimaryWorker) // Changed from AssignedSocialWorker to PrimaryWorker
                    .WithMany(u => u.AssignedCases)
                    .HasForeignKey(c => c.PrimaryWorkerId) // Changed from AssignedSocialWorkerId to PrimaryWorkerId
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(c => c.Organization)
                    .WithMany(o => o.Cases)
                    .HasForeignKey(c => c.OrganizationId)
                    .OnDelete(DeleteBehavior.Restrict);

                // Add missing navigation property configurations
                entity.HasMany(c => c.ServiceReferrals)
                    .WithOne(sr => sr.Case)
                    .HasForeignKey(sr => sr.CaseId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasMany(c => c.CaseNotes)
                    .WithOne(cn => cn.Case)
                    .HasForeignKey(cn => cn.CaseId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasMany(c => c.CaseActivities)
                    .WithOne(ca => ca.Case)
                    .HasForeignKey(ca => ca.CaseId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasMany(c => c.CaseDocuments)
                    .WithOne(cd => cd.Case)
                    .HasForeignKey(cd => cd.CaseId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasMany(c => c.Participants)
                    .WithOne(cp => cp.Case)
                    .HasForeignKey(cp => cp.CaseId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasMany(c => c.InternalReferrals)
                    .WithOne(ir => ir.Case)
                    .HasForeignKey(ir => ir.CaseId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasMany(c => c.Assessments)
                    .WithOne(a => a.Case)
                    .HasForeignKey(a => a.CaseId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(c => c.CreatedBy)
                    .WithMany()
                    .HasForeignKey(c => c.CreatedById)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(c => c.UpdatedBy)
                    .WithMany()
                    .HasForeignKey(c => c.UpdatedById)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // Configure Organization entity
            builder.Entity<Organization>(entity =>
            {
                entity.HasKey(o => o.Id);
                entity.HasIndex(o => o.RegistrationNumber).IsUnique();
                entity.HasIndex(o => new { o.Province, o.OrganizationType });

                // String properties
                entity.Property(o => o.Name).IsRequired().HasMaxLength(200);
                entity.Property(o => o.RegistrationNumber).HasMaxLength(50);
                entity.Property(o => o.ContactEmail).HasMaxLength(100);
                entity.Property(o => o.ContactPhone).HasMaxLength(15);
                entity.Property(o => o.District).HasMaxLength(100);
                entity.Property(o => o.Municipality).HasMaxLength(100);

                // Enum conversions with max lengths
                entity.Property(o => o.OrganizationType)
                    .IsRequired()
                    .HasConversion<string>()
                    .HasMaxLength(50);

                entity.Property(o => o.Province)
                    .HasConversion<string>()
                    .HasMaxLength(50);

                // Relationships
                entity.HasMany(o => o.Users)
                    .WithOne(u => u.Organization)
                    .HasForeignKey(u => u.OrganizationId)
                    .OnDelete(DeleteBehavior.SetNull);

                entity.HasMany(o => o.Cases)
                    .WithOne(c => c.Organization)
                    .HasForeignKey(c => c.OrganizationId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasMany(o => o.Services)
                    .WithOne(s => s.ProviderOrganization)
                    .HasForeignKey(s => s.ProviderOrganizationId)
                    .OnDelete(DeleteBehavior.Restrict);

                // Fixed: Explicit audit relationships with nullability
                entity.HasOne(o => o.CreatedBy)
                    .WithMany()
                    .HasForeignKey(o => o.CreatedById)
                    .OnDelete(DeleteBehavior.Restrict)
                    .IsRequired();

                entity.HasOne(o => o.UpdatedBy)
                    .WithMany()
                    .HasForeignKey(o => o.UpdatedById)
                    .OnDelete(DeleteBehavior.Restrict)
                    .IsRequired(false);  // UpdatedBy is optional
            });

            builder.Entity<ServiceReferral>(entity =>
            {
                entity.HasKey(sr => sr.Id);
                entity.HasIndex(sr => new { sr.Status, sr.ReferralDate });
                entity.HasIndex(sr => sr.CaseId);
                entity.HasIndex(sr => sr.ServiceId);

                // Relationships
                entity.HasOne(sr => sr.Case)
                    .WithMany(c => c.ServiceReferrals)
                    .HasForeignKey(sr => sr.CaseId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(sr => sr.Service)
                    .WithMany(s => s.ServiceReferrals)
                    .HasForeignKey(sr => sr.ServiceId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(sr => sr.ReferredBy)
                    .WithMany()
                    .HasForeignKey(sr => sr.ReferredById)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            builder.Entity<CaseParticipant>(entity =>
            {
                entity.HasKey(cp => cp.Id);
                entity.HasIndex(cp => new { cp.CaseId, cp.UserId }).IsUnique();
                entity.HasIndex(cp => cp.UserId);
                entity.Property(cp => cp.Role).HasConversion<string>().HasMaxLength(50);
                entity.Property(cp => cp.Notes).HasMaxLength(500);

                entity.HasOne(cp => cp.User)
                    .WithMany()
                    .HasForeignKey(cp => cp.UserId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            builder.Entity<InternalCaseReferral>(entity =>
            {
                entity.HasKey(ir => ir.Id);
                entity.HasIndex(ir => new { ir.ToUserId, ir.Status });
                entity.HasIndex(ir => ir.CaseId);
                entity.Property(ir => ir.Status).HasConversion<string>().HasMaxLength(50);
                entity.Property(ir => ir.ServiceArea).IsRequired().HasMaxLength(150);
                entity.Property(ir => ir.Instructions).IsRequired().HasMaxLength(1000);
                entity.Property(ir => ir.CompletionNotes).HasMaxLength(1000);

                entity.HasOne(ir => ir.Person)
                    .WithMany()
                    .HasForeignKey(ir => ir.PersonId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(ir => ir.FromUser)
                    .WithMany()
                    .HasForeignKey(ir => ir.FromUserId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(ir => ir.ToUser)
                    .WithMany()
                    .HasForeignKey(ir => ir.ToUserId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(ir => ir.ParentReferral)
                    .WithMany(ir => ir.FollowOnReferrals)
                    .HasForeignKey(ir => ir.ParentReferralId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            builder.Entity<UserNotification>(entity =>
            {
                entity.HasKey(n => n.Id);
                entity.HasIndex(n => new { n.UserId, n.IsRead, n.CreatedAt });
                entity.Property(n => n.Type).HasConversion<string>().HasMaxLength(80);
                entity.Property(n => n.Title).IsRequired().HasMaxLength(200);
                entity.Property(n => n.Message).IsRequired().HasMaxLength(1000);

                entity.HasOne(n => n.User)
                    .WithMany()
                    .HasForeignKey(n => n.UserId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(n => n.Case)
                    .WithMany()
                    .HasForeignKey(n => n.CaseId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(n => n.InternalReferral)
                    .WithMany()
                    .HasForeignKey(n => n.InternalReferralId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            builder.Entity<ServiceEligibility>(entity =>
            {
                entity.HasKey(e => e.Id);

                entity.Property(e => e.EligibilityType).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Criteria).IsRequired().HasMaxLength(500);
                entity.Property(e => e.Description).HasMaxLength(1000);
                entity.Property(e => e.AgeRange).HasMaxLength(100);
                entity.Property(e => e.IncomeRange).HasMaxLength(100);
                entity.Property(e => e.DisabilityTypes).HasMaxLength(200);
                entity.Property(e => e.GeographicRestrictions).HasMaxLength(200);

                // 🔻 Replace CASCADE with RESTRICT to avoid multiple cascade paths
                entity.HasOne<ApplicationUser>()
                    .WithMany()
                    .HasForeignKey("CreatedById")
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne<ApplicationUser>()
                    .WithMany()
                    .HasForeignKey("UpdatedById")
                    .OnDelete(DeleteBehavior.Restrict);
            });

            foreach (var entityType in builder.Model.GetEntityTypes())
            {
                foreach (var foreignKey in entityType.GetForeignKeys())
                {
                    // Disable cascade delete for all relationships
                    foreignKey.DeleteBehavior = DeleteBehavior.Restrict;
                }
            }

            // Configure Assessment entities
            // ===== Fixed Assessment DbContext Configuration =====
            // In your DisabilityServicesDbContext.cs, in the ConfigureDatabaseIndexes method:

            // Configure Assessment entities
            builder.Entity<Assessment>(entity =>
            {
                entity.HasKey(a => a.Id);
                entity.HasIndex(a => a.AssessmentNumber).IsUnique();
                entity.HasIndex(a => new { a.Status, a.ScheduledDate });
                entity.HasIndex(a => a.PersonId);
                entity.HasIndex(a => a.ConductedById); // Changed from AssessorId

                entity.Property(a => a.AssessmentNumber).IsRequired().HasMaxLength(50);
                entity.Property(a => a.Purpose).IsRequired().HasMaxLength(500);

                entity.HasOne(a => a.Person)
                    .WithMany(p => p.Assessments)
                    .HasForeignKey(a => a.PersonId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(a => a.Case)
                    .WithMany(c => c.Assessments)
                    .HasForeignKey(a => a.CaseId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(a => a.ConductedBy) // Changed from Assessor
                    .WithMany() // No navigation property on ApplicationUser
                    .HasForeignKey(a => a.ConductedById) // Changed from AssessorId
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(a => a.ConsentProvidedBy)
                    .WithMany()
                    .HasForeignKey(a => a.ConsentProvidedById)
                    .OnDelete(DeleteBehavior.SetNull);

                entity.HasMany(a => a.AssessmentDocuments)
                    .WithOne(ad => ad.Assessment)
                    .HasForeignKey(ad => ad.AssessmentId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasMany(a => a.AssessmentScores)
                    .WithOne(ass => ass.Assessment) // Changed variable name from 'as' to 'ass'
                    .HasForeignKey(ass => ass.AssessmentId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            builder.Entity<AssessmentDocument>(entity =>
            {
                entity.HasKey(ad => ad.Id);
                entity.HasIndex(ad => ad.AssessmentId);

                entity.Property(ad => ad.DocumentName).IsRequired().HasMaxLength(200);
                entity.Property(ad => ad.FilePath).IsRequired().HasMaxLength(500);

                entity.HasOne(ad => ad.Assessment)
                    .WithMany(a => a.AssessmentDocuments)
                    .HasForeignKey(ad => ad.AssessmentId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(ad => ad.CreatedBy)
                    .WithMany()
                    .HasForeignKey(ad => ad.CreatedById)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(ad => ad.UpdatedBy)
                    .WithMany()
                    .HasForeignKey(ad => ad.UpdatedById)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            builder.Entity<CaseNoteDocument>(entity =>
            {
                entity.HasKey(cnd => cnd.Id);

                entity.HasIndex(cnd => cnd.CaseNoteId);
                entity.HasIndex(cnd => cnd.UploadedById);

                entity.Property(cnd => cnd.DocumentName).IsRequired().HasMaxLength(200);
                entity.Property(cnd => cnd.FilePath).IsRequired().HasMaxLength(500);
                entity.Property(cnd => cnd.FileType).IsRequired().HasMaxLength(100);
                entity.Property(cnd => cnd.ContentType).IsRequired().HasMaxLength(100);
                entity.Property(cnd => cnd.FileHash).HasMaxLength(32);

                entity.HasOne(cnd => cnd.CaseNote)
                    .WithMany(cn => cn.CaseNoteDocuments)
                    .HasForeignKey(cnd => cnd.CaseNoteId)
                    .OnDelete(DeleteBehavior.Cascade); // This is okay

                entity.HasOne(cnd => cnd.UploadedBy)
                    .WithMany()
                    .HasForeignKey(cnd => cnd.UploadedById)
                    .OnDelete(DeleteBehavior.Restrict);

                // Add these lines ↓↓↓
                entity.HasOne<ApplicationUser>()
                    .WithMany()
                    .HasForeignKey("CreatedById")
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne<ApplicationUser>()
                    .WithMany()
                    .HasForeignKey("UpdatedById")
                    .OnDelete(DeleteBehavior.Restrict);
            });

            builder.Entity<Consent>(entity =>
            {
                entity.HasKey(c => c.Id);

                entity.Property(c => c.Purpose).IsRequired().HasMaxLength(500);
                entity.Property(c => c.Description).IsRequired().HasMaxLength(500);
                entity.Property(c => c.ConsentType).IsRequired().HasMaxLength(50);
                entity.Property(c => c.ConsentMethod).HasMaxLength(100);
                entity.Property(c => c.LegalBasis).HasMaxLength(500);
                entity.Property(c => c.RevokedReason).HasMaxLength(1000);
                entity.Property(c => c.AdditionalNotes).HasMaxLength(1000);

                entity.HasOne(c => c.Person)
                    .WithMany(p => p.Consents)
                    .HasForeignKey(c => c.PersonId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(c => c.ConsentGivenBy)
                    .WithMany()
                    .HasForeignKey(c => c.ConsentGivenById)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne<ApplicationUser>()
                    .WithMany()
                    .HasForeignKey("CreatedById")
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne<ApplicationUser>()
                    .WithMany()
                    .HasForeignKey("UpdatedById")
                    .OnDelete(DeleteBehavior.Restrict);
            });


            builder.Entity<AssessmentScore>(entity =>
            {
                entity.HasKey(e => e.Id);

                entity.Property(e => e.Category).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Subcategory).IsRequired().HasMaxLength(200);
                entity.Property(e => e.Comments).IsRequired().HasMaxLength(500);

                entity.HasOne(e => e.Assessment)
                    .WithMany(a => a.AssessmentScores)
                    .HasForeignKey(e => e.AssessmentId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(e => e.CreatedBy)
                    .WithMany()
                    .HasForeignKey(e => e.CreatedById)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.UpdatedBy)
                    .WithMany()
                    .HasForeignKey(e => e.UpdatedById)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // Configure Case Note entities
            builder.Entity<CaseNote>(entity =>
            {
                entity.HasKey(cn => cn.Id);
                entity.HasIndex(cn => new { cn.CaseId, cn.CreatedAt });

                // Use actual property name (NoteType) instead of alias (Type)
                entity.HasIndex(cn => cn.NoteType);

                // Configure actual property (Title) instead of alias (Subject)
                entity.Property(cn => cn.Title).IsRequired().HasMaxLength(200);
                entity.Property(cn => cn.Content).IsRequired();

                // Add configuration for new properties
                entity.Property(cn => cn.NoteType).HasMaxLength(50);
                entity.Property(cn => cn.Priority).HasMaxLength(50);
                entity.Property(cn => cn.Status).HasMaxLength(50);

                entity.HasOne(cn => cn.Case)
                    .WithMany(c => c.CaseNotes)
                    .HasForeignKey(cn => cn.CaseId)
                    .OnDelete(DeleteBehavior.Restrict);

                // Add configuration for new relationships
                entity.HasOne(cn => cn.Author)
                    .WithMany()
                    .HasForeignKey(cn => cn.AuthorId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(cn => cn.AssignedTo)
                    .WithMany()
                    .HasForeignKey(cn => cn.AssignedToId)
                    .OnDelete(DeleteBehavior.SetNull);

                entity.HasOne(cn => cn.RelatedPerson)
                    .WithMany()
                    .HasForeignKey(cn => cn.RelatedPersonId)
                    .OnDelete(DeleteBehavior.SetNull);

                entity.HasOne(cn => cn.RelatedServiceReferral)
                    .WithMany()
                    .HasForeignKey(cn => cn.RelatedServiceReferralId)
                    .OnDelete(DeleteBehavior.SetNull);

                entity.HasOne(cn => cn.RelatedAssessment)
                    .WithMany()
                    .HasForeignKey(cn => cn.RelatedAssessmentId)
                    .OnDelete(DeleteBehavior.SetNull);

                entity.HasOne(cn => cn.ApprovedBy)
                    .WithMany()
                    .HasForeignKey(cn => cn.ApprovedById)
                    .OnDelete(DeleteBehavior.SetNull);

                entity.HasMany(cn => cn.CaseNoteDocuments)
                    .WithOne(cnd => cnd.CaseNote)
                    .HasForeignKey(cnd => cnd.CaseNoteId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasMany(cn => cn.Comments)
                    .WithOne(c => c.CaseNote)
                    .HasForeignKey(c => c.CaseNoteId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            builder.Entity<CaseNoteComment>(entity =>
            {
                entity.HasKey(cnc => cnc.Id);

                entity.HasOne(cnc => cnc.Author)
                    .WithMany()
                    .HasForeignKey(cnc => cnc.AuthorId)
                    .OnDelete(DeleteBehavior.Restrict); // previously: Cascade

                entity.HasOne(cnc => cnc.CreatedBy)
                    .WithMany()
                    .HasForeignKey(cnc => cnc.CreatedById)
                    .OnDelete(DeleteBehavior.Restrict); // previously: Cascade

                entity.HasOne(cnc => cnc.UpdatedBy)
                    .WithMany()
                    .HasForeignKey(cnc => cnc.UpdatedById)
                    .OnDelete(DeleteBehavior.Restrict); // previously: Cascade

                entity.HasOne(cnc => cnc.CaseNote)
                    .WithMany(cn => cn.Comments)
                    .HasForeignKey(cnc => cnc.CaseNoteId)
                    .OnDelete(DeleteBehavior.Cascade); // this is fine

                entity.HasOne(cnc => cnc.ParentComment)
                    .WithMany()
                    .HasForeignKey(cnc => cnc.ParentCommentId)
                    .OnDelete(DeleteBehavior.NoAction); // Optional: prevents chain deletion
            });


            // Configure Case Document entity
            builder.Entity<CaseDocument>(entity =>
            {
                entity.HasKey(cd => cd.Id);
                entity.HasIndex(cd => cd.CaseId);
                entity.HasIndex(cd => new { cd.DocumentType, cd.Category });
                entity.HasIndex(cd => cd.UploadedById); // Add for better performance
                entity.HasIndex(cd => cd.Status); // Add for better querying

                entity.Property(cd => cd.DocumentName).IsRequired().HasMaxLength(200);
                entity.Property(cd => cd.FilePath).IsRequired().HasMaxLength(500);
                entity.Property(cd => cd.Version).HasMaxLength(100);
                entity.Property(cd => cd.FileType).IsRequired().HasMaxLength(100);
                entity.Property(cd => cd.ContentType).IsRequired().HasMaxLength(100);
                entity.Property(cd => cd.DocumentType).HasMaxLength(100);
                entity.Property(cd => cd.Category).HasMaxLength(100);
                entity.Property(cd => cd.Status).HasMaxLength(50);
                entity.Property(cd => cd.FileHash).HasMaxLength(32);

                entity.HasOne(cd => cd.Case)
                    .WithMany(c => c.CaseDocuments)
                    .HasForeignKey(cd => cd.CaseId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(cd => cd.UploadedBy)
                    .WithMany()
                    .HasForeignKey(cd => cd.UploadedById)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(cd => cd.ApprovedBy)
                    .WithMany()
                    .HasForeignKey(cd => cd.ApprovedById)
                    .OnDelete(DeleteBehavior.SetNull);

                entity.HasOne(cd => cd.RelatedPerson)
                    .WithMany()
                    .HasForeignKey(cd => cd.RelatedPersonId)
                    .OnDelete(DeleteBehavior.SetNull);

                entity.HasOne(cd => cd.RelatedAssessment)
                    .WithMany()
                    .HasForeignKey(cd => cd.RelatedAssessmentId)
                    .OnDelete(DeleteBehavior.SetNull);

                entity.HasOne(cd => cd.RelatedServiceReferral)
                    .WithMany()
                    .HasForeignKey(cd => cd.RelatedServiceReferralId)
                    .OnDelete(DeleteBehavior.SetNull);

                entity.HasOne(cd => cd.CreatedBy)
                    .WithMany()
                    .HasForeignKey(cd => cd.CreatedById)
                    .OnDelete(DeleteBehavior.Restrict); // was .Cascade

                entity.HasOne(cd => cd.UpdatedBy)
                    .WithMany()
                    .HasForeignKey(cd => cd.UpdatedById)
                    .OnDelete(DeleteBehavior.Restrict); // was .Cascade

                entity.HasOne(cd => cd.UploadedBy)
                    .WithMany()
                    .HasForeignKey(cd => cd.UploadedById)
                    .OnDelete(DeleteBehavior.Restrict); // keep as is

                entity.HasOne(cd => cd.ApprovedBy)
                    .WithMany()
                    .HasForeignKey(cd => cd.ApprovedById)
                    .OnDelete(DeleteBehavior.SetNull); // keep as is

            });

            // Configure Case Activity entity
            builder.Entity<CaseActivity>(entity =>
            {
                entity.HasKey(ca => ca.Id);
                entity.HasIndex(ca => new { ca.CaseId, ca.ActivityDate });
                entity.HasIndex(ca => new { ca.Status, ca.DueDate });
                entity.HasIndex(ca => ca.AssignedToId);
                entity.HasIndex(ca => ca.PerformedById); // Add for better performance

                entity.Property(ca => ca.Title).IsRequired().HasMaxLength(200);
                entity.Property(ca => ca.ActivityType).IsRequired().HasMaxLength(100);
                entity.Property(ca => ca.Status).HasMaxLength(50);
                entity.Property(ca => ca.Notes).HasMaxLength(1000);
                entity.Property(ca => ca.Location).HasMaxLength(200);
                entity.Property(ca => ca.Outcome).HasMaxLength(500);

                entity.HasOne(ca => ca.Case)
                    .WithMany(c => c.CaseActivities)
                    .HasForeignKey(ca => ca.CaseId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(ca => ca.PerformedBy)
                    .WithMany()
                    .HasForeignKey(ca => ca.PerformedById)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(ca => ca.AssignedTo)
                    .WithMany()
                    .HasForeignKey(ca => ca.AssignedToId)
                    .OnDelete(DeleteBehavior.SetNull);

                entity.HasOne(ca => ca.RelatedPerson)
                    .WithMany()
                    .HasForeignKey(ca => ca.RelatedPersonId)
                    .OnDelete(DeleteBehavior.SetNull);

                entity.HasOne(ca => ca.RelatedServiceReferral)
                    .WithMany()
                    .HasForeignKey(ca => ca.RelatedServiceReferralId)
                    .OnDelete(DeleteBehavior.SetNull);

                entity.HasOne(ca => ca.RelatedAssessment)
                    .WithMany()
                    .HasForeignKey(ca => ca.RelatedAssessmentId)
                    .OnDelete(DeleteBehavior.SetNull);

                entity.HasOne(ca => ca.RelatedCaseNote)
                    .WithMany()
                    .HasForeignKey(ca => ca.RelatedCaseNoteId)
                    .OnDelete(DeleteBehavior.SetNull);

                entity.HasOne(ca => ca.ApprovedBy)
                    .WithMany()
                    .HasForeignKey(ca => ca.ApprovedById)
                    .OnDelete(DeleteBehavior.Restrict); // Changed from SetNull

                entity.HasOne(ca => ca.AssignedTo)
                    .WithMany()
                    .HasForeignKey(ca => ca.AssignedToId)
                    .OnDelete(DeleteBehavior.Restrict); // Changed from SetNull

                entity.HasOne(ca => ca.CreatedBy)
                    .WithMany()
                    .HasForeignKey(ca => ca.CreatedById)
                    .OnDelete(DeleteBehavior.Restrict); // Already fine

                entity.HasOne(ca => ca.UpdatedBy)
                    .WithMany()
                    .HasForeignKey(ca => ca.UpdatedById)
                    .OnDelete(DeleteBehavior.Restrict); // Already fine

                entity.HasOne(ca => ca.PerformedBy)
                    .WithMany()
                    .HasForeignKey(ca => ca.PerformedById)
                    .OnDelete(DeleteBehavior.Restrict); // Already fine

            });

            builder.Entity<AssessmentTemplate>(entity =>
            {
                entity.HasKey(at => at.Id);

                entity.HasIndex(at => at.AssessmentType);
                entity.HasIndex(at => at.IsActive);
                entity.HasIndex(at => new { at.AssessmentType, at.Version });
                entity.HasIndex(at => at.DisplayOrder);

                entity.Property(at => at.Name).IsRequired().HasMaxLength(200);
                entity.Property(at => at.Description).HasMaxLength(1000);
                entity.Property(at => at.AssessmentType).IsRequired().HasMaxLength(100);
                entity.Property(at => at.Version).IsRequired().HasMaxLength(20);
                entity.Property(at => at.Instructions).HasMaxLength(1000);
                entity.Property(at => at.ScoringInstructions).HasMaxLength(500);

                // Sections
                entity.HasMany(at => at.Sections)
                    .WithOne(s => s.AssessmentTemplate)
                    .HasForeignKey(s => s.AssessmentTemplateId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(at => at.CreatedBy)
                    .WithMany()
                    .HasForeignKey(at => at.CreatedById)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(at => at.UpdatedBy)
                    .WithMany()
                    .HasForeignKey(at => at.UpdatedById)
                    .OnDelete(DeleteBehavior.Restrict);
            });


            builder.Entity<AssessmentTemplateSection>(entity =>
            {
                entity.HasKey(ats => ats.Id);
                entity.HasIndex(ats => new { ats.AssessmentTemplateId, ats.DisplayOrder });
                entity.HasIndex(ats => ats.AssessmentTemplateId);

                entity.Property(ats => ats.SectionName).IsRequired().HasMaxLength(200);
                entity.Property(ats => ats.Description).HasMaxLength(1000);
                entity.Property(ats => ats.ScoringInstructions).HasMaxLength(500);
                entity.Property(ats => ats.MaxScore).HasColumnType("decimal(18,2)");

                entity.HasOne(ats => ats.AssessmentTemplate)
                    .WithMany(t => t.Sections)
                    .HasForeignKey(ats => ats.AssessmentTemplateId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasMany(ats => ats.Questions)
                    .WithOne(q => q.AssessmentTemplateSection)
                    .HasForeignKey(q => q.AssessmentTemplateSectionId)
                    .OnDelete(DeleteBehavior.Cascade);

                // 🚫 Avoid multiple cascades to AspNetUsers
                entity.HasOne<ApplicationUser>()
                    .WithMany()
                    .HasForeignKey("CreatedById")
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne<ApplicationUser>()
                    .WithMany()
                    .HasForeignKey("UpdatedById")
                    .OnDelete(DeleteBehavior.Restrict);
            });


            builder.Entity<AssessmentTemplateQuestion>(entity =>
            {
                entity.HasKey(atq => atq.Id);
                entity.HasIndex(atq => new { atq.AssessmentTemplateSectionId, atq.DisplayOrder });
                entity.HasIndex(atq => atq.AssessmentTemplateSectionId);

                entity.Property(atq => atq.QuestionText).IsRequired().HasMaxLength(1000);
                entity.Property(atq => atq.QuestionType).IsRequired().HasMaxLength(50);
                entity.Property(atq => atq.HelpText).HasMaxLength(500);
                entity.Property(atq => atq.ValidationRules).HasMaxLength(500);
                entity.Property(atq => atq.MaxScore).HasColumnType("decimal(18,2)");

                entity.HasOne(atq => atq.AssessmentTemplateSection)
                    .WithMany(s => s.Questions)
                    .HasForeignKey(atq => atq.AssessmentTemplateSectionId)
                    .OnDelete(DeleteBehavior.Cascade);

                // 🚫 Prevent cascade path error
                entity.HasOne<ApplicationUser>()
                    .WithMany()
                    .HasForeignKey("CreatedById")
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne<ApplicationUser>()
                    .WithMany()
                    .HasForeignKey("UpdatedById")
                    .OnDelete(DeleteBehavior.Restrict);
            });


            // Configure Audit Log entity
            builder.Entity<AuditLog>(entity =>
            {
                entity.HasKey(al => al.Id);
                entity.HasIndex(al => new { al.EntityType, al.EntityId });
                entity.HasIndex(al => new { al.UserId, al.Timestamp });
                entity.HasIndex(al => al.Action);

                entity.Property(al => al.EntityType).IsRequired().HasMaxLength(100);
                entity.Property(al => al.Action).IsRequired().HasMaxLength(50);
                entity.Property(al => al.Details).HasMaxLength(2000);
                entity.Property(al => al.IpAddress).HasMaxLength(45);
                entity.Property(al => al.UserAgent).HasMaxLength(500);
            });

            // Configure decimal precision
            foreach (var property in builder.Model.GetEntityTypes()
                .SelectMany(t => t.GetProperties())
                .Where(p => p.ClrType == typeof(decimal) || p.ClrType == typeof(decimal?)))
            {
                property.SetColumnType("decimal(18,2)");
            }

            // Configure enum conversions
            builder.Entity<Person>()
                .Property(p => p.Gender)
                .HasConversion<string>();

            builder.Entity<Person>()
                .Property(p => p.PrimaryDisability)
                .HasConversion<string>();

            builder.Entity<Person>()
                    .Property(p => p.Province)
                    .HasConversion(
                        v => v.HasValue ? ConvertProvinceToString(v.Value) : null,
                        v => string.IsNullOrEmpty(v) ? (Province?)null : ConvertStringToProvince(v)
                    );

            builder.Entity<Case>()
                .Property(c => c.Status)
                .HasConversion<string>();

            builder.Entity<Case>()
                .Property(c => c.Priority)
                .HasConversion<string>();

            builder.Entity<Organization>()
                .Property(o => o.OrganizationType)
                .HasConversion<string>();

            builder.Entity<Organization>()
                    .Property(o => o.Province)
                    .HasConversion(
                        v => v.HasValue ? ConvertProvinceToString(v.Value) : null,
                        v => string.IsNullOrEmpty(v) ? (Province?)null : ConvertStringToProvince(v)
                    );

            builder.Entity<ServiceReferral>()
                .Property(sr => sr.Status)
                .HasConversion<string>();

            builder.Entity<ServiceReferral>()
                .Property(sr => sr.Priority)
                .HasConversion<string>();

            builder.Entity<Assessment>()
                .Property(a => a.AssessmentType)
                .HasConversion<string>();

            builder.Entity<Assessment>()
                .Property(a => a.Status)
                .HasConversion<string>();

            builder.Entity<Assessment>()
                .Property(a => a.DisabilityLevel)
                .HasConversion<string>();

            builder.Entity<CaseNote>()
                .Property(cn => cn.NoteType)
                .HasConversion<string>();

            builder.Entity<CaseNote>()
                .Property(cn => cn.Priority)
                .HasConversion<string>();

            builder.Entity<CaseDocument>()
                .Property(cd => cd.DocumentType)
                .HasConversion<string>();

            builder.Entity<CaseDocument>()
                .Property(cd => cd.Category)
                .HasConversion<string>();

            builder.Entity<CaseActivity>()
                .Property(ca => ca.ActivityType)
                .HasConversion<string>();

            builder.Entity<CaseActivity>()
                .Property(ca => ca.Status)
                .HasConversion<string>();

            builder.Entity<CaseActivity>()
                .Property(ca => ca.Priority)
                .HasConversion<string>();

            builder.Entity<AssessmentTemplate>()
                .Property(at => at.AssessmentType)
                .HasConversion<string>();

            builder.Entity<AssessmentTemplateQuestion>()
                .Property(atq => atq.QuestionType)
                .HasConversion<string>();

            builder.Entity<Consent>()
                .Property(c => c.ConsentType)
                .HasConversion<string>();

            builder.Entity<AuditLog>()
                .Property(al => al.Action)
                .HasConversion<string>();

            // Configure cascade behavior
            foreach (var entityType in builder.Model.GetEntityTypes())
            {
                foreach (var foreignKey in entityType.GetForeignKeys())
                {
                    if (foreignKey.PrincipalEntityType.ClrType == typeof(ApplicationUser))
                    {
                        foreignKey.DeleteBehavior = DeleteBehavior.Restrict;
                    }
                }
            }

            // Re-enable cascade delete for parent-child collections that need orphan deletion
            builder.Entity<Person>()
                .HasMany(p => p.DisabilityProfiles)
                .WithOne(dp => dp.Person)
                .HasForeignKey(dp => dp.PersonId)
                .OnDelete(DeleteBehavior.Cascade);

            // Seed data should be LAST
            SeedAdminUser(builder);
        }

        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            // Update timestamps before saving
            UpdateTimestamps();

            // TODO: Implement audit trail creation
            var result = await base.SaveChangesAsync(cancellationToken);

            // TODO: Save audit entries after successful save

            return result;
        }

        private void SeedAdminUser(ModelBuilder builder)
        {
            var adminUserId = Guid.NewGuid();
            var adminUser = new ApplicationUser
            {
                Id = adminUserId,
                UserName = "admin@example.com",
                NormalizedUserName = "ADMIN@EXAMPLE.COM",
                Email = "admin@example.com",
                NormalizedEmail = "ADMIN@EXAMPLE.COM",
                EmailConfirmed = true,
                SecurityStamp = Guid.NewGuid().ToString()
            };

            var passwordHasher = new PasswordHasher<ApplicationUser>();
            adminUser.PasswordHash = passwordHasher.HashPassword(adminUser, "Admin@123");

            builder.Entity<ApplicationUser>().HasData(adminUser);

            // Don't try to seed CreatedById/UpdatedById for all entities
            // This should be handled by your application logic
        }
        private static string ConvertProvinceToString(Province province)
        {
            return province switch
            {
                Province.WesternCape => "Western Cape",
                Province.EasternCape => "Eastern Cape",
                Province.NorthernCape => "Northern Cape",
                Province.FreeState => "Free State",
                Province.KwaZuluNatal => "KwaZulu-Natal",
                Province.Gauteng => "Gauteng",
                Province.Mpumalanga => "Mpumalanga",
                Province.Limpopo => "Limpopo",
                Province.NorthWest => "North West",
                _ => province.ToString()
            };
        }

        private static Province ConvertStringToProvince(string provinceString)
        {
            return provinceString switch
            {
                "Western Cape" => Province.WesternCape,
                "Eastern Cape" => Province.EasternCape,
                "Northern Cape" => Province.NorthernCape,
                "Free State" => Province.FreeState,
                "KwaZulu-Natal" => Province.KwaZuluNatal,
                "Gauteng" => Province.Gauteng,
                "Mpumalanga" => Province.Mpumalanga,
                "Limpopo" => Province.Limpopo,
                "North West" => Province.NorthWest,
                _ => throw new ArgumentException($"Unknown province: {provinceString}")
            };
        }
        private void UpdateTimestamps()
        {
            var entries = ChangeTracker.Entries<BaseEntity>();

            foreach (var entry in entries)
            {
                switch (entry.State)
                {
                    case EntityState.Added:
                        entry.Entity.CreatedAt = DateTime.UtcNow;
                        entry.Entity.UpdatedAt = DateTime.UtcNow;
                        break;
                    case EntityState.Modified:
                        entry.Entity.UpdatedAt = DateTime.UtcNow;
                        break;
                }
            }
        }
    }
}
