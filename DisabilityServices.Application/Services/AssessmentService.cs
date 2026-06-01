using AutoMapper;
using DisabilityServices.Application.DTOs;
using DisabilityServices.Application.Interfaces;
using DisabilityServices.Core.Entities;
using DisabilityServices.Core.Enums;
using DisabilityServices.Core.Interfaces.Services;
using DisabilityServices.Core.Models.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DisabilityServices.Application.Services
{
    public class AssessmentService : IAssessmentService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<AssessmentService> _logger;
        private readonly IAuditService _auditService;
        private readonly ICurrentUserService _currentUserService;

        public AssessmentService(
            IUnitOfWork unitOfWork,
            IMapper mapper,
            ILogger<AssessmentService> logger,
            IAuditService auditService,
            ICurrentUserService currentUserService)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
            _auditService = auditService;
            _currentUserService = currentUserService;
        }

        public async Task<PagedResult<AssessmentDto>> SearchAssessmentsAsync(AssessmentSearchDto searchDto)
        {
            // Start with base query and apply filters first
            IQueryable<Assessment> query = _unitOfWork.Assessments.AsQueryable();

            // Apply filters based on your actual AssessmentSearchDto
            if (searchDto.PersonId.HasValue)
                query = query.Where(a => a.PersonId == searchDto.PersonId.Value);

            if (searchDto.CaseId.HasValue)
                query = query.Where(a => a.CaseId == searchDto.CaseId.Value);

            if (!string.IsNullOrEmpty(searchDto.AssessmentType))
                query = query.Where(a => a.AssessmentType == searchDto.AssessmentType);

            if (!string.IsNullOrEmpty(searchDto.Status))
                query = query.Where(a => a.Status == searchDto.Status);

            if (searchDto.AssessorId.HasValue)
                query = query.Where(a => a.ConductedById == searchDto.AssessorId.Value);

            if (searchDto.ScheduledDateFrom.HasValue)
                query = query.Where(a => a.ScheduledDate >= searchDto.ScheduledDateFrom.Value);

            if (searchDto.ScheduledDateTo.HasValue)
                query = query.Where(a => a.ScheduledDate <= searchDto.ScheduledDateTo.Value);

            if (searchDto.CompletedDateFrom.HasValue)
                query = query.Where(a => a.CompletedDate >= searchDto.CompletedDateFrom.Value);

            if (searchDto.CompletedDateTo.HasValue)
                query = query.Where(a => a.CompletedDate <= searchDto.CompletedDateTo.Value);

            if (searchDto.OrganizationId.HasValue)
            {
                // Filter by organization through the assessor's organization
                query = query.Where(a => a.ConductedBy.OrganizationId == searchDto.OrganizationId.Value);
            }

            // Get total count before applying includes (for performance)
            var totalCount = await query.CountAsync();

            // Apply includes after filtering
            query = query
                .Include(a => a.Person)
                .Include(a => a.Case)
                .Include(a => a.ConductedBy) // Using correct property name
                .Include(a => a.ConsentProvidedBy)
                .Include(a => a.AssessmentDocuments)
                .Include(a => a.AssessmentScores);

            // Apply sorting
            if (!string.IsNullOrEmpty(searchDto.SortBy))
            {
                switch (searchDto.SortBy.ToLower())
                {
                    case "scheduleddate":
                        query = searchDto.SortDescending
                            ? query.OrderByDescending(a => a.ScheduledDate)
                            : query.OrderBy(a => a.ScheduledDate);
                        break;
                    case "assessmentdate":
                        query = searchDto.SortDescending
                            ? query.OrderByDescending(a => a.AssessmentDate)
                            : query.OrderBy(a => a.AssessmentDate);
                        break;
                    case "completeddate":
                        query = searchDto.SortDescending
                            ? query.OrderByDescending(a => a.CompletedDate)
                            : query.OrderBy(a => a.CompletedDate);
                        break;
                    case "assessmentnumber":
                        query = searchDto.SortDescending
                            ? query.OrderByDescending(a => a.AssessmentNumber)
                            : query.OrderBy(a => a.AssessmentNumber);
                        break;
                    case "status":
                        query = searchDto.SortDescending
                            ? query.OrderByDescending(a => a.Status)
                            : query.OrderBy(a => a.Status);
                        break;
                    case "personname":
                        query = searchDto.SortDescending
                            ? query.OrderByDescending(a => a.Person.LastName).ThenByDescending(a => a.Person.FirstName)
                            : query.OrderBy(a => a.Person.LastName).ThenBy(a => a.Person.FirstName);
                        break;
                    default:
                        query = query.OrderByDescending(a => a.ScheduledDate);
                        break;
                }
            }
            else
            {
                query = query.OrderByDescending(a => a.ScheduledDate);
            }

            var assessments = await query
                .Skip((searchDto.Page - 1) * searchDto.PageSize)
                .Take(searchDto.PageSize)
                .ToListAsync();

            var assessmentDtos = _mapper.Map<List<AssessmentDto>>(assessments);

            return new PagedResult<AssessmentDto>
            {
                Items = assessmentDtos,
                TotalCount = totalCount,
                Page = searchDto.Page,
                PageSize = searchDto.PageSize
            };
        }

        public async Task<AssessmentDto?> GetAssessmentByIdAsync(Guid id)
        {
            var assessment = await _unitOfWork.Assessments.AsQueryable()
                .Include(a => a.Person)
                .Include(a => a.Case)
                .Include(a => a.ConductedBy) // Using correct property name
                .Include(a => a.ConsentProvidedBy)
                .Include(a => a.AssessmentDocuments)
                .Include(a => a.AssessmentScores.OrderBy(s => s.DisplayOrder))
                .FirstOrDefaultAsync(a => a.Id == id);

            if (assessment == null)
                return null;

            await _auditService.LogAsync(
                "Read", // Using string instead of enum
                "Assessment",
                id,
                $"Assessment {assessment.AssessmentNumber} accessed",
                _currentUserService.UserId);

            return _mapper.Map<AssessmentDto>(assessment);
        }

        public async Task<AssessmentDto> CreateAssessmentAsync(CreateAssessmentDto createDto, Guid userId)
        {
            // Validate person exists
            var person = await _unitOfWork.Persons.GetByIdAsync(createDto.PersonId);
            if (person == null)
                throw new NotFoundException($"Person with ID {createDto.PersonId} not found");

            // Validate case exists (only if CaseId is provided)
            if (createDto.CaseId.HasValue)
            {
                var caseEntity = await _unitOfWork.Cases.GetByIdAsync(createDto.CaseId.Value);
                if (caseEntity == null)
                    throw new NotFoundException($"Case with ID {createDto.CaseId} not found");
            }

            // Validate assessor exists
            var assessor = await _unitOfWork.Users.GetByIdAsync(createDto.AssessorId);
            if (assessor == null)
                throw new NotFoundException($"Assessor with ID {createDto.AssessorId} not found");

            // Check consent
            if (!createDto.ConsentProvided)
                throw new BusinessException("Consent is required for assessment");

            var assessment = _mapper.Map<Assessment>(createDto);
            assessment.Id = Guid.NewGuid();
            assessment.AssessmentNumber = await GenerateAssessmentNumberAsync();
            assessment.Status = nameof(AssessmentStatus.Scheduled); // Using string representation
            assessment.AssessmentDate = createDto.ScheduledDate; // Set initial assessment date
            assessment.ConsentDate = createDto.ConsentProvided ? DateTime.UtcNow : null;
            assessment.CreatedAt = DateTime.UtcNow;
            assessment.UpdatedAt = DateTime.UtcNow;
            assessment.CreatedById = userId;
            assessment.UpdatedById = userId;

            await _unitOfWork.Assessments.AddAsync(assessment);
            await _unitOfWork.SaveChangesAsync();

            await _auditService.LogAsync(
                "Create", // Using string instead of enum
                "Assessment",
                assessment.Id,
                $"Assessment {assessment.AssessmentNumber} created for {person.FirstName} {person.LastName}",
                userId);

            _logger.LogInformation(
                "Assessment {AssessmentId} created for person {PersonId} by user {UserId}",
                assessment.Id, createDto.PersonId, userId);

            return await GetAssessmentByIdAsync(assessment.Id) ??
                throw new InvalidOperationException("Failed to retrieve created assessment");
        }

        public async Task<AssessmentDto> UpdateAssessmentAsync(Guid id, UpdateAssessmentDto updateDto, Guid userId)
        {
            var assessment = await _unitOfWork.Assessments.AsQueryable()
                .Include(a => a.AssessmentScores)
                .FirstOrDefaultAsync(a => a.Id == id);

            if (assessment == null)
                throw new NotFoundException($"Assessment with ID {id} not found");

            var originalStatus = assessment.Status;

            // Update assessment properties
            _mapper.Map(updateDto, assessment);
            assessment.UpdatedAt = DateTime.UtcNow;
            assessment.UpdatedById = userId;

            // Auto-set completion date when status becomes completed
            if (updateDto.Status == nameof(AssessmentStatus.Completed) && assessment.CompletedDate == null)
                assessment.CompletedDate = DateTime.UtcNow;

            // Update scores
            assessment.AssessmentScores.Clear();
            foreach (var scoreDto in updateDto.Scores)
            {
                var score = _mapper.Map<AssessmentScore>(scoreDto);
                if (!scoreDto.Id.HasValue || scoreDto.Id == Guid.Empty)
                    score.Id = Guid.NewGuid();
                else
                    score.Id = scoreDto.Id.Value;

                score.AssessmentId = assessment.Id;
                score.CreatedAt = DateTime.UtcNow;
                score.CreatedById = userId;
                assessment.AssessmentScores.Add(score);
            }

            await _unitOfWork.SaveChangesAsync();

            await _auditService.LogAsync(
                "Update", // Using string instead of enum
                "Assessment",
                id,
                $"Assessment {assessment.AssessmentNumber} updated. Status: {originalStatus} → {updateDto.Status}",
                userId);

            _logger.LogInformation(
                "Assessment {AssessmentId} updated by user {UserId}",
                id, userId);

            return await GetAssessmentByIdAsync(id) ??
                throw new InvalidOperationException("Failed to retrieve updated assessment");
        }

        public async Task<bool> CancelAssessmentAsync(Guid id, Guid userId, string reason)
        {
            var assessment = await _unitOfWork.Assessments.GetByIdAsync(id);
            if (assessment == null)
                return false;

            if (assessment.Status == nameof(AssessmentStatus.Completed) || assessment.Status == nameof(AssessmentStatus.Cancelled))
                throw new BusinessException("Cannot cancel completed or already cancelled assessment");

            assessment.Status = nameof(AssessmentStatus.Cancelled);
            assessment.Notes = string.IsNullOrEmpty(assessment.Notes)
                ? $"Cancelled: {reason}"
                : $"{assessment.Notes}\nCancelled: {reason}";
            assessment.UpdatedAt = DateTime.UtcNow;
            assessment.UpdatedById = userId;

            await _unitOfWork.SaveChangesAsync();

            await _auditService.LogAsync(
                "Update", // Using string instead of enum
                "Assessment",
                id,
                $"Assessment {assessment.AssessmentNumber} cancelled: {reason}",
                userId);

            return true;
        }

        public async Task<bool> RescheduleAssessmentAsync(Guid id, DateTime newDate, Guid userId)
        {
            var assessment = await _unitOfWork.Assessments.GetByIdAsync(id);
            if (assessment == null)
                return false;

            if (assessment.Status == nameof(AssessmentStatus.Completed) || assessment.Status == nameof(AssessmentStatus.Cancelled))
                throw new BusinessException("Cannot reschedule completed or cancelled assessment");

            var oldDate = assessment.ScheduledDate;
            assessment.ScheduledDate = newDate;
            assessment.Status = nameof(AssessmentStatus.Rescheduled);
            assessment.UpdatedAt = DateTime.UtcNow;
            assessment.UpdatedById = userId;

            await _unitOfWork.SaveChangesAsync();

            await _auditService.LogAsync(
                "Update", // Using string instead of enum
                "Assessment",
                id,
                $"Assessment {assessment.AssessmentNumber} rescheduled from {oldDate:yyyy-MM-dd HH:mm} to {newDate:yyyy-MM-dd HH:mm}",
                userId);

            return true;
        }

        public async Task<List<AssessmentDto>> GetAssessmentsByPersonAsync(Guid personId)
        {
            var assessments = await _unitOfWork.Assessments.AsQueryable()
                .Include(a => a.Case)
                .Include(a => a.ConductedBy) // Using correct property name
                .Include(a => a.AssessmentScores)
                .Where(a => a.PersonId == personId)
                .OrderByDescending(a => a.ScheduledDate)
                .ToListAsync();

            return _mapper.Map<List<AssessmentDto>>(assessments);
        }

        public async Task<List<AssessmentDto>> GetAssessmentsByCaseAsync(Guid caseId)
        {
            var assessments = await _unitOfWork.Assessments.AsQueryable()
                .Include(a => a.Person)
                .Include(a => a.ConductedBy) // Using correct property name
                .Include(a => a.AssessmentScores)
                .Where(a => a.CaseId == caseId)
                .OrderByDescending(a => a.ScheduledDate)
                .ToListAsync();

            return _mapper.Map<List<AssessmentDto>>(assessments);
        }

        public async Task<List<AssessmentDto>> GetUpcomingAssessmentsAsync(Guid? assessorId = null)
        {
            var today = DateTime.UtcNow.Date;
            var nextWeek = today.AddDays(7);

            var query = _unitOfWork.Assessments.AsQueryable()
                .Include(a => a.Person)
                .Include(a => a.Case)
                .Include(a => a.ConductedBy) // Using correct property name
                .Where(a => a.Status == nameof(AssessmentStatus.Scheduled) &&
                           a.ScheduledDate.Date >= today &&
                           a.ScheduledDate.Date <= nextWeek);

            if (assessorId.HasValue)
                query = query.Where(a => a.ConductedById == assessorId.Value); // Using correct property

            var assessments = await query
                .OrderBy(a => a.ScheduledDate)
                .ToListAsync();

            return _mapper.Map<List<AssessmentDto>>(assessments);
        }

        public async Task<List<AssessmentDto>> GetOverdueAssessmentsAsync()
        {
            var today = DateTime.UtcNow.Date;

            var assessments = await _unitOfWork.Assessments.AsQueryable()
                .Include(a => a.Person)
                .Include(a => a.Case)
                .Include(a => a.ConductedBy) // Using correct property name
                .Where(a => (a.Status == nameof(AssessmentStatus.Scheduled) || a.Status == nameof(AssessmentStatus.InProgress)) &&
                           a.ScheduledDate.Date < today)
                .OrderBy(a => a.ScheduledDate)
                .ToListAsync();

            return _mapper.Map<List<AssessmentDto>>(assessments);
        }

        public async Task<AssessmentSummaryDto> GetAssessmentSummaryAsync(Guid? assessorId = null)
        {
            var query = _unitOfWork.Assessments.AsQueryable();

            if (assessorId.HasValue)
                query = query.Where(a => a.ConductedById == assessorId.Value); // Using correct property

            var assessments = await query.ToListAsync();

            var today = DateTime.UtcNow.Date;

            var summary = new AssessmentSummaryDto
            {
                TotalAssessments = assessments.Count,
                ScheduledAssessments = assessments.Count(a => a.Status == nameof(AssessmentStatus.Scheduled)),
                CompletedAssessments = assessments.Count(a => a.Status == nameof(AssessmentStatus.Completed)),
                OverdueAssessments = assessments.Count(a =>
                    (a.Status == nameof(AssessmentStatus.Scheduled) || a.Status == nameof(AssessmentStatus.InProgress)) &&
                    a.ScheduledDate.Date < today),
                RequiringFollowUp = assessments.Count(a => a.RequiresFollowUp),
                AssessmentsByType = assessments
                    .GroupBy(a => a.AssessmentType)
                    .ToDictionary(g => g.Key, g => g.Count()),
                AssessmentsByDisabilityLevel = assessments
                    .Where(a => !string.IsNullOrEmpty(a.DisabilityLevel)) // Changed to string check
                    .GroupBy(a => a.DisabilityLevel!)
                    .ToDictionary(g => g.Key, g => g.Count())
            };

            return summary;
        }

        public async Task<string> GenerateAssessmentNumberAsync()
        {
            var year = DateTime.UtcNow.Year;
            var lastAssessment = await _unitOfWork.Assessments.AsQueryable()
                .Where(a => a.AssessmentNumber.StartsWith($"ASS{year}"))
                .OrderByDescending(a => a.AssessmentNumber)
                .FirstOrDefaultAsync();

            int nextNumber = 1;
            if (lastAssessment != null)
            {
                var lastNumberPart = lastAssessment.AssessmentNumber.Substring(7); // Remove "ASS2024" prefix
                if (int.TryParse(lastNumberPart, out int lastNumber))
                    nextNumber = lastNumber + 1;
            }

            return $"ASS{year}{nextNumber:D6}";
        }
    }

    // Exception classes (add these if they don't exist)
    public class NotFoundException : Exception
    {
        public NotFoundException(string message) : base(message) { }
    }

    public class BusinessException : Exception
    {
        public BusinessException(string message) : base(message) { }
    }
}