using DisabilityServices.Application.Interfaces;
using DisabilityServices.Core.Entities;
using DisabilityServices.Core.Interfaces;
using DisabilityServices.Core.Interfaces.Repositories;
using DisabilityServices.Infrastructure.Data.Repositories;
using Microsoft.EntityFrameworkCore.Storage;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DisabilityServices.Infrastructure.Data
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly DisabilityServicesDbContext _context; // Updated context name
        private IDbContextTransaction? _transaction;

        // Generic repositories for entities that inherit from BaseEntity
        private IRepository<Person>? _persons;
        private IRepository<Case>? _cases;
        private IRepository<Organization>? _organizations;
        private IRepository<ServiceType>? _serviceTypes;
        private IRepository<Service>? _services;
        private IRepository<ServiceReferral>? _serviceReferrals;
        private IRepository<ServiceCategory>? _serviceCategories;
        private IRepository<Assessment>? _assessments;
        private IRepository<AssessmentDocument>? _assessmentDocuments;
        private IRepository<AssessmentScore>? _assessmentScores;
        private IRepository<AssessmentTemplate>? _assessmentTemplates;
        private IRepository<AssessmentTemplateSection>? _assessmentTemplateSections;
        private IRepository<AssessmentTemplateQuestion>? _assessmentTemplateQuestions;
        private IRepository<CaseNote>? _caseNotes;
        private IRepository<CaseNoteDocument>? _caseNoteDocuments;
        private IRepository<CaseNoteComment>? _caseNoteComments;
        private IRepository<CaseDocument>? _caseDocuments;
        private IRepository<CaseActivity>? _caseActivities;
        private IRepository<CaseParticipant>? _caseParticipants;
        private IRepository<InternalCaseReferral>? _internalCaseReferrals;
        private IRepository<UserNotification>? _userNotifications;
        private IRepository<DataPermission>? _dataPermissions;
        private IRepository<ServiceEligibility>? _serviceEligibilities;
        private IRepository<Visit>? _visits;

        // Specialized repositories for complex entities
        private IApplicationUserRepository? _users;
        private IRoleRepository? _roles;
        private IConsentRepository? _consents;
        private IAuditLogRepository? _auditLogs;

        public UnitOfWork(
            DisabilityServicesDbContext context,
            IApplicationUserRepository userRepository,
            IRoleRepository roleRepository,
            IConsentRepository consentRepository,
            IAuditLogRepository auditLogRepository)
        {
            _context = context;
            _users = userRepository;
            _roles = roleRepository;
            _consents = consentRepository;
            _auditLogs = auditLogRepository;
        }

        // Generic repositories
        public IRepository<Person> Persons => _persons ??= new Repository<Person>(_context);
        public IRepository<Case> Cases => _cases ??= new Repository<Case>(_context);
        public IRepository<Organization> Organizations => _organizations ??= new Repository<Organization>(_context);
        public IRepository<ServiceType> ServiceTypes => _serviceTypes ??= new Repository<ServiceType>(_context);
        public IRepository<Service> Services => _services ??= new Repository<Service>(_context);
        public IRepository<ServiceReferral> ServiceReferrals => _serviceReferrals ??= new Repository<ServiceReferral>(_context);
        public IRepository<ServiceCategory> ServiceCategories => _serviceCategories ??= new Repository<ServiceCategory>(_context);
        public IRepository<Assessment> Assessments => _assessments ??= new Repository<Assessment>(_context);
        public IRepository<AssessmentDocument> AssessmentDocuments => _assessmentDocuments ??= new Repository<AssessmentDocument>(_context);
        public IRepository<AssessmentScore> AssessmentScores => _assessmentScores ??= new Repository<AssessmentScore>(_context);
        public IRepository<AssessmentTemplate> AssessmentTemplates => _assessmentTemplates ??= new Repository<AssessmentTemplate>(_context);
        public IRepository<AssessmentTemplateSection> AssessmentTemplateSections => _assessmentTemplateSections ??= new Repository<AssessmentTemplateSection>(_context);
        public IRepository<AssessmentTemplateQuestion> AssessmentTemplateQuestions => _assessmentTemplateQuestions ??= new Repository<AssessmentTemplateQuestion>(_context);
        public IRepository<CaseNote> CaseNotes => _caseNotes ??= new Repository<CaseNote>(_context);
        public IRepository<CaseNoteDocument> CaseNoteDocuments => _caseNoteDocuments ??= new Repository<CaseNoteDocument>(_context);
        public IRepository<CaseNoteComment> CaseNoteComments => _caseNoteComments ??= new Repository<CaseNoteComment>(_context);
        public IRepository<CaseDocument> CaseDocuments => _caseDocuments ??= new Repository<CaseDocument>(_context);
        public IRepository<CaseActivity> CaseActivities => _caseActivities ??= new Repository<CaseActivity>(_context);
        public IRepository<CaseParticipant> CaseParticipants => _caseParticipants ??= new Repository<CaseParticipant>(_context);
        public IRepository<InternalCaseReferral> InternalCaseReferrals => _internalCaseReferrals ??= new Repository<InternalCaseReferral>(_context);
        public IRepository<UserNotification> UserNotifications => _userNotifications ??= new Repository<UserNotification>(_context);
        public IRepository<DataPermission> DataPermissions => _dataPermissions ??= new Repository<DataPermission>(_context);
        public IRepository<ServiceEligibility> ServiceEligibilities => _serviceEligibilities ??= new Repository<ServiceEligibility>(_context);
        public IRepository<Visit> Visits => _visits ??= new Repository<Visit>(_context);

        // Specialized repositories (injected via constructor)
        public IApplicationUserRepository Users => _users ?? throw new InvalidOperationException("ApplicationUserRepository not initialized");
        public IRoleRepository Roles => _roles ?? throw new InvalidOperationException("RoleRepository not initialized");
        public IConsentRepository Consents => _consents ?? throw new InvalidOperationException("ConsentRepository not initialized");
        public IAuditLogRepository AuditLogs => _auditLogs ?? throw new InvalidOperationException("AuditLogRepository not initialized");

        public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            return await _context.SaveChangesAsync(cancellationToken);
        }

        public async Task BeginTransactionAsync(CancellationToken cancellationToken = default)
        {
            _transaction = await _context.Database.BeginTransactionAsync(cancellationToken);
        }

        public async Task CommitTransactionAsync(CancellationToken cancellationToken = default)
        {
            if (_transaction != null)
            {
                await _transaction.CommitAsync(cancellationToken);
                await _transaction.DisposeAsync();
                _transaction = null;
            }
        }

        public async Task RollbackTransactionAsync(CancellationToken cancellationToken = default)
        {
            if (_transaction != null)
            {
                await _transaction.RollbackAsync(cancellationToken);
                await _transaction.DisposeAsync();
                _transaction = null;
            }
        }

        public void Dispose()
        {
            _transaction?.Dispose();
            _context.Dispose();
        }

        public IQueryable<ApplicationUser> AsQueryable()
        {
            return _context.Users.AsQueryable();
        }

    }
}
