using DisabilityServices.Core.Entities;
using DisabilityServices.Core.Interfaces;
using DisabilityServices.Core.Interfaces.Repositories;
using Microsoft.AspNetCore.Identity;
using System;
using System.Threading.Tasks;

namespace DisabilityServices.Application.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        // Existing repositories
        IRepository<Person> Persons { get; }
        IRepository<Case> Cases { get; }
        IRepository<Organization> Organizations { get; }
        IQueryable<ApplicationUser> AsQueryable();

        // User management - Use specialized repository for ApplicationUser
        IApplicationUserRepository Users { get; }

        // Role management - Use specialized repository for Identity roles
        IRoleRepository Roles { get; }

        // Consent management - Use specialized repository if Consent doesn't inherit from BaseEntity
        IConsentRepository Consents { get; }

        // Audit logs - Use specialized repository since AuditLog doesn't inherit from BaseEntity
        IAuditLogRepository AuditLogs { get; }

        // New service management repositories
        IRepository<ServiceType> ServiceTypes { get; }
        IRepository<Service> Services { get; }
        IRepository<ServiceReferral> ServiceReferrals { get; }
        IRepository<ServiceCategory> ServiceCategories { get; }

        // Assessment management repositories
        IRepository<Assessment> Assessments { get; }
        IRepository<AssessmentDocument> AssessmentDocuments { get; }
        IRepository<AssessmentScore> AssessmentScores { get; }

        // Assessment template repositories (create these entities if needed)
        IRepository<AssessmentTemplate> AssessmentTemplates { get; }
        IRepository<AssessmentTemplateSection> AssessmentTemplateSections { get; }
        IRepository<AssessmentTemplateQuestion> AssessmentTemplateQuestions { get; }

        // Case notes and documentation repositories
        IRepository<CaseNote> CaseNotes { get; }
        IRepository<CaseNoteDocument> CaseNoteDocuments { get; }
        IRepository<CaseNoteComment> CaseNoteComments { get; }
        IRepository<CaseDocument> CaseDocuments { get; }
        IRepository<CaseActivity> CaseActivities { get; }
        IRepository<CaseParticipant> CaseParticipants { get; }
        IRepository<InternalCaseReferral> InternalCaseReferrals { get; }
        IRepository<UserNotification> UserNotifications { get; }


        // Data permission repository
        IRepository<DataPermission> DataPermissions { get; }

        // Service eligibility repository
        IRepository<ServiceEligibility> ServiceEligibilities { get; }

        // Visit repository
        IRepository<Visit> Visits { get; }

        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
        Task BeginTransactionAsync(CancellationToken cancellationToken = default);
        Task CommitTransactionAsync(CancellationToken cancellationToken = default);
        Task RollbackTransactionAsync(CancellationToken cancellationToken = default);
    }
}
