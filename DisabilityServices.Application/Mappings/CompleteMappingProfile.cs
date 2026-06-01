using AutoMapper;
using DisabilityServices.Application.DTOs;
using DisabilityServices.Application.DTOs.Request;
using DisabilityServices.Core.Entities;
using DisabilityServices.Core.Enums;
using System.Text.Json;

namespace DisabilityServices.Application.Mappings
{
    public class CompleteMappingProfile : Profile
    {
        public CompleteMappingProfile()
        {
            // Service to ServiceDto mapping
            CreateMap<Service, ServiceDto>()
                .ForMember(dest => dest.Category, opt => opt.MapFrom(src => src.Category))
                .ForMember(dest => dest.ProviderOrganization, opt => opt.MapFrom(src => src.ProviderOrganization))
                .ForMember(dest => dest.ServiceTypeName, opt => opt.MapFrom(src => src.ServiceType != null ? src.ServiceType.Name : null))
                .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.Category != null ? src.Category.Name : null))
                .ForMember(dest => dest.GeographicCoverage, opt => opt.Ignore())
                .ForMember(dest => dest.EligibilityCriteria, opt => opt.Ignore())
                .ForMember(dest => dest.ContactInfo, opt => opt.Ignore())
                .AfterMap((src, dest) =>
                {
                    try
                    {
                        dest.GeographicCoverage = string.IsNullOrEmpty(src.GeographicCoverageJson)
                            ? new List<string>()
                            : JsonSerializer.Deserialize<List<string>>(src.GeographicCoverageJson) ?? new List<string>();

                        dest.EligibilityCriteria = string.IsNullOrEmpty(src.EligibilityCriteriaJson)
                            ? new List<string>()
                            : JsonSerializer.Deserialize<List<string>>(src.EligibilityCriteriaJson) ?? new List<string>();

                        dest.ContactInfo = string.IsNullOrEmpty(src.ContactInfoJson)
                            ? new Dictionary<string, string>()
                            : JsonSerializer.Deserialize<Dictionary<string, string>>(src.ContactInfoJson) ?? new Dictionary<string, string>();
                    }
                    catch (JsonException)
                    {
                        dest.GeographicCoverage ??= new List<string>();
                        dest.EligibilityCriteria ??= new List<string>();
                        dest.ContactInfo ??= new Dictionary<string, string>();
                    }
                });

            // CreateServiceDto to Service mapping
            CreateMap<CreateServiceDto, Service>()
                 .ForMember(dest => dest.Id, opt => opt.Ignore())
                 .ForMember(dest => dest.CategoryId, opt => opt.MapFrom(src => src.CategoryId))
                 .ForMember(dest => dest.ProviderOrganizationId, opt => opt.MapFrom(src => src.OrganizationId))
                 .ForMember(dest => dest.Category, opt => opt.Ignore())
                 .ForMember(dest => dest.ServiceType, opt => opt.Ignore())
                 .ForMember(dest => dest.ProviderOrganization, opt => opt.Ignore())
                 .ForMember(dest => dest.GeographicCoverageJson, opt => opt.Ignore())
                 .ForMember(dest => dest.EligibilityCriteriaJson, opt => opt.Ignore())
                 .ForMember(dest => dest.ContactInfoJson, opt => opt.Ignore())
                 .ForMember(dest => dest.WaitingListCount, opt => opt.MapFrom(src => src.WaitingListCount ?? 0))
                 .ForMember(dest => dest.CurrentWaitingList, opt => opt.MapFrom(src => src.WaitingListCount ?? 0))
                 .ForMember(dest => dest.ContactPerson, opt => opt.MapFrom(src => string.Empty))
                 .ForMember(dest => dest.ContactPhone, opt => opt.MapFrom(src => string.Empty))
                 .ForMember(dest => dest.ContactEmail, opt => opt.MapFrom(src => string.Empty))
                 .ForMember(dest => dest.Address, opt => opt.MapFrom(src => src.Location ?? string.Empty))
                 .ForMember(dest => dest.ServiceReferrals, opt => opt.Ignore())
                 .ForMember(dest => dest.ServiceEligibilities, opt => opt.Ignore())
                 .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
                 .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore())
                 .ForMember(dest => dest.CreatedById, opt => opt.Ignore())
                 .ForMember(dest => dest.UpdatedById, opt => opt.Ignore())
                 .AfterMap((src, dest) =>
                 {
                     try
                     {
                         dest.GeographicCoverageJson = src.Eligibilities == null || !src.Eligibilities.Any()
                             ? null
                             : JsonSerializer.Serialize(src.Eligibilities);

                         dest.EligibilityCriteriaJson = src.Eligibilities == null || !src.Eligibilities.Any()
                             ? null
                             : JsonSerializer.Serialize(src.Eligibilities);

                         dest.ContactInfoJson = string.IsNullOrEmpty(src.ContactInfo)
                             ? null
                             : JsonSerializer.Serialize(new Dictionary<string, string> { { "info", src.ContactInfo } });
                     }
                     catch (JsonException)
                     {
                         dest.GeographicCoverageJson = null;
                         dest.EligibilityCriteriaJson = null;
                         dest.ContactInfoJson = null;
                     }
                 });

            // UpdateServiceDto to Service mapping
            CreateMap<UpdateServiceDto, Service>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.ProviderOrganizationId, opt => opt.Ignore())
                .ForMember(dest => dest.ProviderOrganization, opt => opt.Ignore())
                .ForMember(dest => dest.ServiceType, opt => opt.Ignore())
                .ForMember(dest => dest.GeographicCoverageJson, opt => opt.Ignore())
                .ForMember(dest => dest.EligibilityCriteriaJson, opt => opt.Ignore())
                .ForMember(dest => dest.ContactInfoJson, opt => opt.Ignore())
                .ForMember(dest => dest.WaitingListCount, opt => opt.MapFrom(src => src.WaitingListCount ?? 0))
                .ForMember(dest => dest.CurrentWaitingList, opt => opt.MapFrom(src => src.WaitingListCount ?? 0))
                .ForMember(dest => dest.ContactPerson, opt => opt.MapFrom(src => string.Empty))
                .ForMember(dest => dest.ContactPhone, opt => opt.MapFrom(src => string.Empty))
                .ForMember(dest => dest.ContactEmail, opt => opt.MapFrom(src => string.Empty))
                .ForMember(dest => dest.Address, opt => opt.MapFrom(src => src.Location ?? string.Empty))
                .ForMember(dest => dest.ServiceReferrals, opt => opt.Ignore())
                .ForMember(dest => dest.ServiceEligibilities, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedById, opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedById, opt => opt.Ignore())
                .AfterMap((src, dest) =>
                {
                    try
                    {
                        dest.GeographicCoverageJson = src.Eligibilities == null || !src.Eligibilities.Any()
                            ? null
                            : JsonSerializer.Serialize(src.Eligibilities);

                        dest.EligibilityCriteriaJson = src.Eligibilities == null || !src.Eligibilities.Any()
                            ? null
                            : JsonSerializer.Serialize(src.Eligibilities);

                        dest.ContactInfoJson = string.IsNullOrEmpty(src.ContactInfo)
                            ? null
                            : JsonSerializer.Serialize(new Dictionary<string, string> { { "info", src.ContactInfo } });
                    }
                    catch (JsonException)
                    {
                        dest.GeographicCoverageJson = null;
                        dest.EligibilityCriteriaJson = null;
                        dest.ContactInfoJson = null;
                    }
                });

            CreateMap<Service, ServiceSummaryDto>()
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name ?? string.Empty))
                .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src =>
                    src.Category != null ? src.Category.Name : string.Empty));

            // ServiceCategory to ServiceCategoryDto mapping
            CreateMap<DisabilityServices.Core.Entities.ServiceCategory, ServiceCategoryDto>()
                .ForMember(dest => dest.ParentCategoryName, opt => opt.MapFrom(src =>
                    src.ParentCategory != null ? src.ParentCategory.Name : null))
                .ForMember(dest => dest.ServiceTypeName, opt => opt.MapFrom(src =>
                    src.ServiceType != null ? src.ServiceType.Name : null))
                .ForMember(dest => dest.SubCategories, opt => opt.MapFrom(src => src.SubCategories))
                .ForMember(dest => dest.ServiceCount, opt => opt.MapFrom(src =>
                    src.Services != null ? src.Services.Count(s => s.IsActive) : 0));

            // Alternative mapping for hierarchy view
            CreateMap<DisabilityServices.Core.Entities.ServiceCategory, ServiceCategoryHierarchyDto>()
                .ForMember(dest => dest.ParentCategoryName, opt => opt.MapFrom(src =>
                    src.ParentCategory != null ? src.ParentCategory.Name : null))
                .ForMember(dest => dest.SubCategories, opt => opt.MapFrom(src => src.SubCategories))
                .ForMember(dest => dest.ServiceCount, opt => opt.MapFrom(src =>
                    src.Services != null ? src.Services.Count(s => s.IsActive) : 0));

            // ServiceCategory to Summary DTO
            CreateMap<DisabilityServices.Core.Entities.ServiceCategory, ServiceCategorySummaryDto>()
                .ForMember(dest => dest.ServiceCount, opt => opt.MapFrom(src =>
                    src.Services != null ? src.Services.Count(s => s.IsActive) : 0));

            CreateMap<CreateServiceCategoryDto, DisabilityServices.Core.Entities.ServiceCategory>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.ParentCategory, opt => opt.Ignore())
                .ForMember(dest => dest.ServiceType, opt => opt.Ignore())
                .ForMember(dest => dest.SubCategories, opt => opt.Ignore())
                .ForMember(dest => dest.Services, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedById, opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedById, opt => opt.Ignore());

            CreateMap<UpdateServiceCategoryDto, DisabilityServices.Core.Entities.ServiceCategory>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.ParentCategoryId, opt => opt.Ignore()) // Don't update parent via update DTO
                .ForMember(dest => dest.ParentCategory, opt => opt.Ignore())
                .ForMember(dest => dest.ServiceType, opt => opt.Ignore())
                .ForMember(dest => dest.SubCategories, opt => opt.Ignore())
                .ForMember(dest => dest.Services, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedById, opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedById, opt => opt.Ignore());

            // ServiceReferral mappings - corrected to match your DTO structure
            CreateMap<ServiceReferral, ServiceReferralDto>()
                .ForMember(dest => dest.Service, opt => opt.MapFrom(src => src.Service))
                .ForMember(dest => dest.ReferringUserId, opt => opt.MapFrom(src => src.ReferredById))
                .ForMember(dest => dest.ReferringUser, opt => opt.MapFrom(src => src.ReferredBy))
                .ForMember(dest => dest.ReferringOrganizationId, opt => opt.MapFrom(src => src.ReferringOrganizationId ?? src.ReferredBy.OrganizationId))
                .ForMember(dest => dest.ReferringOrganization, opt => opt.MapFrom(src => src.ReferringOrganization ?? src.ReferredBy.Organization))
                .ForMember(dest => dest.ReceivingOrganizationId, opt => opt.MapFrom(src => src.ReceivingOrganizationId ?? src.Service.ProviderOrganizationId))
                .ForMember(dest => dest.ReceivingOrganization, opt => opt.MapFrom(src => src.ReceivingOrganization ?? src.Service.ProviderOrganization))
                .ForMember(dest => dest.CaseNumber, opt => opt.MapFrom(src => src.Case.CaseNumber))
                .ForMember(dest => dest.PersonName, opt => opt.MapFrom(src =>
                    $"{src.Person.FirstName} {src.Person.LastName}"))
                .ForMember(dest => dest.ServiceName, opt => opt.MapFrom(src => src.Service.Name))
                .ForMember(dest => dest.OrganizationName, opt => opt.MapFrom(src => src.Service.ProviderOrganization.Name))
                .ForMember(dest => dest.ReferredByName, opt => opt.MapFrom(src =>
                    $"{src.ReferredBy.FirstName} {src.ReferredBy.LastName}"))
                .ForMember(dest => dest.AppointmentDate, opt => opt.MapFrom(src => src.ExpectedServiceDate))
                .ForMember(dest => dest.CompletionDate, opt => opt.MapFrom(src => src.CompletedDate))
                .ForMember(dest => dest.Urgency, opt => opt.MapFrom(src => src.Priority)) // Map Priority to Urgency if needed
                .ForMember(dest => dest.Outcome, opt => opt.MapFrom(src => src.Outcome));

            CreateMap<CreateServiceReferralDto, ServiceReferral>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.PersonId, opt => opt.Ignore()) // Will be set from Case
                .ForMember(dest => dest.ReferredById, opt => opt.Ignore()) // Set by service layer
                .ForMember(dest => dest.ReferralDate, opt => opt.MapFrom(src => DateTime.UtcNow))
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => "Pending"))
                .ForMember(dest => dest.Priority, opt => opt.MapFrom(src => src.Priority))
                .ForMember(dest => dest.ReferralReason, opt => opt.MapFrom(src => src.ReferralReason))
                .ForMember(dest => dest.Notes, opt => opt.MapFrom(src => src.Notes))
                .ForMember(dest => dest.ExpectedServiceDate, opt => opt.MapFrom(src => src.AppointmentDate))
                .ForMember(dest => dest.ActualServiceDate, opt => opt.Ignore()) // Set later
                .ForMember(dest => dest.CompletedDate, opt => opt.Ignore())
                .ForMember(dest => dest.ConsentProvided, opt => opt.MapFrom(src => src.ConsentProvided))
                .ForMember(dest => dest.ConsentDate, opt => opt.MapFrom(src => src.ConsentProvided ? DateTime.UtcNow : (DateTime?)null))
                .ForMember(dest => dest.FollowUpDate, opt => opt.MapFrom(src => src.FollowUpDate))
                .ForMember(dest => dest.RequiresFollowUp, opt => opt.MapFrom(src => src.FollowUpDate.HasValue))
                .ForMember(dest => dest.ReferralNumber, opt => opt.Ignore()) // Generated by service
                .ForMember(dest => dest.Outcome, opt => opt.Ignore())
                .ForMember(dest => dest.RejectionReason, opt => opt.Ignore())
                .ForMember(dest => dest.FollowUpNotes, opt => opt.Ignore())
                // Navigation properties - ignore
                .ForMember(dest => dest.Person, opt => opt.Ignore())
                .ForMember(dest => dest.Case, opt => opt.Ignore())
                .ForMember(dest => dest.Service, opt => opt.Ignore())
                .ForMember(dest => dest.ReferredBy, opt => opt.Ignore())
                // Base entity properties - ignore
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedById, opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedById, opt => opt.Ignore());

            CreateMap<UpdateServiceReferralDto, ServiceReferral>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.PersonId, opt => opt.Ignore())
                .ForMember(dest => dest.CaseId, opt => opt.Ignore())
                .ForMember(dest => dest.ServiceId, opt => opt.Ignore())
                .ForMember(dest => dest.ReferredById, opt => opt.Ignore())
                .ForMember(dest => dest.ReferralDate, opt => opt.Ignore())
                .ForMember(dest => dest.ReferralReason, opt => opt.Ignore())
                .ForMember(dest => dest.ConsentProvided, opt => opt.Ignore())
                .ForMember(dest => dest.ConsentDate, opt => opt.Ignore())
                .ForMember(dest => dest.ReferralNumber, opt => opt.Ignore())
                // Map the properties that actually exist in UpdateServiceReferralDto
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status))
                .ForMember(dest => dest.Priority, opt => opt.MapFrom(src => src.Priority))
                .ForMember(dest => dest.Notes, opt => opt.MapFrom(src => src.Notes))
                .ForMember(dest => dest.ExpectedServiceDate, opt => opt.MapFrom(src => src.AppointmentDate))
                .ForMember(dest => dest.ActualServiceDate, opt => opt.MapFrom(src => src.AppointmentDate))
                .ForMember(dest => dest.CompletedDate, opt => opt.MapFrom(src => src.CompletionDate))
                .ForMember(dest => dest.FollowUpDate, opt => opt.MapFrom(src => src.FollowUpDate))
                .ForMember(dest => dest.Outcome, opt => opt.MapFrom(src => src.Outcome))
                .ForMember(dest => dest.RequiresFollowUp, opt => opt.MapFrom(src => src.FollowUpDate.HasValue))
                // Properties that don't exist in DTO - ignore or set defaults
                .ForMember(dest => dest.RejectionReason, opt => opt.Ignore()) // Not in DTO
                .ForMember(dest => dest.FollowUpNotes, opt => opt.Ignore()) // Not in DTO
                                                                            // Navigation properties - ignore
                .ForMember(dest => dest.Person, opt => opt.Ignore())
                .ForMember(dest => dest.Case, opt => opt.Ignore())
                .ForMember(dest => dest.Service, opt => opt.Ignore())
                .ForMember(dest => dest.ReferredBy, opt => opt.Ignore())
                // Base entity properties - ignore
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedById, opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedById, opt => opt.Ignore());

            // Assessment mappings - corrected for your DTO structure
            CreateMap<Assessment, AssessmentDto>()
                .ForMember(dest => dest.ConductedBy, opt => opt.MapFrom(src => src.ConductedBy))
                .ForMember(dest => dest.Score, opt => opt.Ignore()) // Handle in AfterMap
                .ForMember(dest => dest.PersonName, opt => opt.MapFrom(src =>
                    $"{src.Person.FirstName} {src.Person.LastName}"))
                .ForMember(dest => dest.CaseNumber, opt => opt.MapFrom(src => src.Case != null ? src.Case.CaseNumber : ""))
                .ForMember(dest => dest.AssessorName, opt => opt.MapFrom(src =>
                    $"{src.ConductedBy.FirstName} {src.ConductedBy.LastName}"))
                .ForMember(dest => dest.ConsentProvidedByName, opt => opt.MapFrom(src =>
                    src.ConsentProvidedBy != null ? $"{src.ConsentProvidedBy.FirstName} {src.ConsentProvidedBy.LastName}" : ""))
                .ForMember(dest => dest.Documents, opt => opt.MapFrom(src => src.AssessmentDocuments))
                .ForMember(dest => dest.Scores, opt => opt.MapFrom(src => src.AssessmentScores.OrderBy(s => s.DisplayOrder)))
                .ForMember(dest => dest.ConductedById, opt => opt.MapFrom(src => src.ConductedById))
                .ForMember(dest => dest.ScheduledDate, opt => opt.MapFrom(src => src.AssessmentDate))
                .AfterMap((src, dest) =>
                {
                    try
                    {
                        dest.Score = string.IsNullOrEmpty(src.ScoreJson)
                            ? new Dictionary<string, object>()
                            : JsonSerializer.Deserialize<Dictionary<string, object>>(src.ScoreJson) ?? new Dictionary<string, object>();
                    }
                    catch (JsonException)
                    {
                        dest.Score = new Dictionary<string, object>();
                    }
                });

            CreateMap<CreateAssessmentDto, Assessment>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.ConductedById, opt => opt.MapFrom(src => src.AssessorId))
                .ForMember(dest => dest.AssessmentNumber, opt => opt.Ignore())
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => "Scheduled"))
                .ForMember(dest => dest.AssessmentDate, opt => opt.MapFrom(src => src.ScheduledDate))
                .ForMember(dest => dest.ConsentProvidedById, opt => opt.MapFrom(src => src.ConsentProvidedById))
                .ForMember(dest => dest.CompletedDate, opt => opt.Ignore())
                .ForMember(dest => dest.Findings, opt => opt.Ignore())
                .ForMember(dest => dest.Recommendations, opt => opt.Ignore())
                .ForMember(dest => dest.ScoreJson, opt => opt.Ignore())
                .ForMember(dest => dest.Summary, opt => opt.Ignore())
                .ForMember(dest => dest.DisabilityLevel, opt => opt.Ignore())
                .ForMember(dest => dest.SupportNeeds, opt => opt.Ignore())
                .ForMember(dest => dest.RequiresFollowUp, opt => opt.Ignore())
                .ForMember(dest => dest.NextAssessmentDate, opt => opt.Ignore())
                .ForMember(dest => dest.Location, opt => opt.MapFrom(src => src.Location))
                .ForMember(dest => dest.EstimatedDurationMinutes, opt => opt.MapFrom(src => src.EstimatedDurationMinutes))
                .ForMember(dest => dest.Instructions, opt => opt.MapFrom(src => src.Instructions))
                .ForMember(dest => dest.Notes, opt => opt.MapFrom(src => src.Notes))
                .ForMember(dest => dest.Purpose, opt => opt.MapFrom(src => src.Purpose))
                .ForMember(dest => dest.Person, opt => opt.Ignore())
                .ForMember(dest => dest.Case, opt => opt.Ignore())
                .ForMember(dest => dest.ConductedBy, opt => opt.Ignore())
                .ForMember(dest => dest.ConsentProvidedBy, opt => opt.Ignore())
                .ForMember(dest => dest.AssessmentDocuments, opt => opt.Ignore())
                .ForMember(dest => dest.AssessmentScores, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedById, opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedById, opt => opt.Ignore());

            CreateMap<UpdateAssessmentDto, Assessment>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.PersonId, opt => opt.Ignore())
                .ForMember(dest => dest.CaseId, opt => opt.Ignore())
                .ForMember(dest => dest.ConductedById, opt => opt.Ignore())
                .ForMember(dest => dest.AssessmentNumber, opt => opt.Ignore())
                .ForMember(dest => dest.Purpose, opt => opt.Ignore())
                .ForMember(dest => dest.ConsentProvided, opt => opt.Ignore())
                .ForMember(dest => dest.ConsentDate, opt => opt.Ignore())
                .ForMember(dest => dest.ConsentProvidedById, opt => opt.Ignore())
                .ForMember(dest => dest.ScoreJson, opt => opt.Ignore()) // Handle in AfterMap
                .ForMember(dest => dest.AssessmentDate, opt => opt.MapFrom(src => src.AssessmentDate))
                .ForMember(dest => dest.Person, opt => opt.Ignore())
                .ForMember(dest => dest.Case, opt => opt.Ignore())
                .ForMember(dest => dest.ConductedBy, opt => opt.Ignore())
                .ForMember(dest => dest.ConsentProvidedBy, opt => opt.Ignore())
                .ForMember(dest => dest.AssessmentDocuments, opt => opt.Ignore())
                .ForMember(dest => dest.AssessmentScores, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedById, opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedById, opt => opt.Ignore())
                .AfterMap((src, dest) =>
                {
                    try
                    {
                        dest.ScoreJson = src.Score == null ? null : JsonSerializer.Serialize(src.Score);
                    }
                    catch (JsonException)
                    {
                        dest.ScoreJson = null;
                    }
                });

            // CaseNote to CaseNoteDto mapping
            CreateMap<CaseNote, CaseNoteDto>()
                .ForMember(dest => dest.Author, opt => opt.MapFrom(src => src.Author))
                .ForMember(dest => dest.CaseNumber, opt => opt.MapFrom(src => src.Case.CaseNumber))
                .ForMember(dest => dest.AssignedToName, opt => opt.MapFrom(src =>
                    src.AssignedTo != null ? $"{src.AssignedTo.FirstName} {src.AssignedTo.LastName}" : ""))
                .ForMember(dest => dest.ApprovedByName, opt => opt.MapFrom(src =>
                    src.ApprovedBy != null ? $"{src.ApprovedBy.FirstName} {src.ApprovedBy.LastName}" : ""))
                .ForMember(dest => dest.RelatedPersonName, opt => opt.MapFrom(src =>
                    src.RelatedPerson != null ? $"{src.RelatedPerson.FirstName} {src.RelatedPerson.LastName}" : ""))
                .ForMember(dest => dest.Documents, opt => opt.MapFrom(src => src.CaseNoteDocuments))
                .ForMember(dest => dest.Comments, opt => opt.MapFrom(src => src.Comments.Where(c => c.ParentCommentId == null)))
                // Map entity properties to DTO properties correctly
                .ForMember(dest => dest.Title, opt => opt.MapFrom(src => src.Title))
                .ForMember(dest => dest.Content, opt => opt.MapFrom(src => src.Content))
                .ForMember(dest => dest.Type, opt => opt.MapFrom(src => src.NoteType)) // Map entity.NoteType to DTO.Type
                .ForMember(dest => dest.NoteType, opt => opt.MapFrom(src => src.NoteType)) // Map entity.NoteType to DTO.NoteType
                .ForMember(dest => dest.IsConfidential, opt => opt.MapFrom(src => src.IsConfidential))
                .ForMember(dest => dest.Priority, opt => opt.MapFrom(src => src.Priority))
                .ForMember(dest => dest.Tags, opt => opt.MapFrom(src => string.Empty)) // Entity doesn't have Tags, set empty or ignore
                .ForMember(dest => dest.FollowUpDate, opt => opt.MapFrom(src => src.FollowUpDate))
                .ForMember(dest => dest.IsFollowUpComplete, opt => opt.MapFrom(src => false)) // Entity doesn't have this, compute or set default
                .ForMember(dest => dest.AssignedToId, opt => opt.MapFrom(src => src.AssignedToId))
                .ForMember(dest => dest.RequiresApproval, opt => opt.MapFrom(src => src.RequiresApproval))
                .ForMember(dest => dest.IsApproved, opt => opt.MapFrom(src => src.ApprovedDate.HasValue)) // Compute from ApprovedDate
                .ForMember(dest => dest.ApprovedById, opt => opt.MapFrom(src => src.ApprovedById))
                .ForMember(dest => dest.ApprovedDate, opt => opt.MapFrom(src => src.ApprovedDate));

            // CreateCaseNoteDto to CaseNote mapping
            CreateMap<CreateCaseNoteDto, CaseNote>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.AuthorId, opt => opt.Ignore()) // Set by service layer
            .ForMember(dest => dest.Title, opt => opt.MapFrom(src => src.Title))
            .ForMember(dest => dest.Content, opt => opt.MapFrom(src => src.Content))
            .ForMember(dest => dest.NoteType, opt => opt.MapFrom(src => src.NoteType)) // Use NoteType from DTO, not Type
            .ForMember(dest => dest.IsConfidential, opt => opt.MapFrom(src => src.IsConfidential))
            .ForMember(dest => dest.Priority, opt => opt.MapFrom(src => src.Priority))
            .ForMember(dest => dest.FollowUpDate, opt => opt.MapFrom(src => src.FollowUpDate))
            .ForMember(dest => dest.AssignedToId, opt => opt.MapFrom(src => src.AssignedToId))
            .ForMember(dest => dest.RequiresApproval, opt => opt.MapFrom(src => src.RequiresApproval))
            .ForMember(dest => dest.RelatedPersonId, opt => opt.MapFrom(src => src.RelatedPersonId))
            .ForMember(dest => dest.RelatedServiceReferralId, opt => opt.MapFrom(src => src.RelatedServiceReferralId))
            .ForMember(dest => dest.RelatedAssessmentId, opt => opt.MapFrom(src => src.RelatedAssessmentId))
            // Set default values for entity properties
            .ForMember(dest => dest.Status, opt => opt.MapFrom(src => "Draft"))
            .ForMember(dest => dest.IsTemplate, opt => opt.MapFrom(src => false))
            // Properties not in DTO - ignore
            .ForMember(dest => dest.ApprovedById, opt => opt.Ignore())
            .ForMember(dest => dest.ApprovedDate, opt => opt.Ignore())
            .ForMember(dest => dest.ApprovalNotes, opt => opt.Ignore())
            .ForMember(dest => dest.TemplateCategory, opt => opt.Ignore())
            // Navigation properties - ignore
            .ForMember(dest => dest.Case, opt => opt.Ignore())
            .ForMember(dest => dest.Author, opt => opt.Ignore())
            .ForMember(dest => dest.AssignedTo, opt => opt.Ignore())
            .ForMember(dest => dest.ApprovedBy, opt => opt.Ignore())
            .ForMember(dest => dest.RelatedPerson, opt => opt.Ignore())
            .ForMember(dest => dest.RelatedServiceReferral, opt => opt.Ignore())
            .ForMember(dest => dest.RelatedAssessment, opt => opt.Ignore())
            .ForMember(dest => dest.Comments, opt => opt.Ignore())
            .ForMember(dest => dest.CaseNoteDocuments, opt => opt.Ignore())
            // Base entity properties - ignore
            .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
            .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedById, opt => opt.Ignore())
            .ForMember(dest => dest.UpdatedById, opt => opt.Ignore());

            // UpdateCaseNoteDto to CaseNote mapping
            CreateMap<UpdateCaseNoteDto, CaseNote>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.CaseId, opt => opt.Ignore())
                .ForMember(dest => dest.AuthorId, opt => opt.Ignore())
                .ForMember(dest => dest.Title, opt => opt.MapFrom(src => src.Title))
                .ForMember(dest => dest.Content, opt => opt.MapFrom(src => src.Content))
                .ForMember(dest => dest.NoteType, opt => opt.MapFrom(src => src.Type)) // Map DTO.Type to entity.NoteType
                .ForMember(dest => dest.IsConfidential, opt => opt.MapFrom(src => src.IsConfidential))
                .ForMember(dest => dest.Priority, opt => opt.MapFrom(src => src.Priority))
                .ForMember(dest => dest.FollowUpDate, opt => opt.MapFrom(src => src.FollowUpDate))
                .ForMember(dest => dest.AssignedToId, opt => opt.MapFrom(src => src.AssignedToId))
                .ForMember(dest => dest.Status, opt => opt.Ignore()) // Don't update status via this DTO
                .ForMember(dest => dest.RequiresApproval, opt => opt.Ignore())
                .ForMember(dest => dest.ApprovedById, opt => opt.Ignore())
                .ForMember(dest => dest.ApprovedDate, opt => opt.Ignore())
                .ForMember(dest => dest.ApprovalNotes, opt => opt.Ignore())
                .ForMember(dest => dest.IsTemplate, opt => opt.Ignore())
                .ForMember(dest => dest.TemplateCategory, opt => opt.Ignore())
                .ForMember(dest => dest.RelatedPersonId, opt => opt.Ignore())
                .ForMember(dest => dest.RelatedServiceReferralId, opt => opt.Ignore())
                .ForMember(dest => dest.RelatedAssessmentId, opt => opt.Ignore())
                // Navigation properties - ignore
                .ForMember(dest => dest.Case, opt => opt.Ignore())
                .ForMember(dest => dest.Author, opt => opt.Ignore())
                .ForMember(dest => dest.AssignedTo, opt => opt.Ignore())
                .ForMember(dest => dest.ApprovedBy, opt => opt.Ignore())
                .ForMember(dest => dest.RelatedPerson, opt => opt.Ignore())
                .ForMember(dest => dest.RelatedServiceReferral, opt => opt.Ignore())
                .ForMember(dest => dest.RelatedAssessment, opt => opt.Ignore())
                .ForMember(dest => dest.Comments, opt => opt.Ignore())
                .ForMember(dest => dest.CaseNoteDocuments, opt => opt.Ignore())
                // Base entity properties - ignore
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedById, opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedById, opt => opt.Ignore());

            // Assessment supporting entities
            CreateMap<AssessmentDocument, AssessmentDocumentDto>();
            CreateMap<CreateAssessmentDocumentDto, AssessmentDocument>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.AssessmentId, opt => opt.Ignore())
                .ForMember(dest => dest.FilePath, opt => opt.Ignore())
                .ForMember(dest => dest.FileSizeBytes, opt => opt.Ignore())
                .ForMember(dest => dest.ContentType, opt => opt.Ignore())
                .ForMember(dest => dest.IsUploaded, opt => opt.Ignore())
                .ForMember(dest => dest.UploadedDate, opt => opt.Ignore())
                .ForMember(dest => dest.Assessment, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedById, opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedById, opt => opt.Ignore());

            CreateMap<AssessmentScore, AssessmentScoreDto>();
            CreateMap<CreateAssessmentScoreDto, AssessmentScore>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.AssessmentId, opt => opt.Ignore())
                .ForMember(dest => dest.Assessment, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedById, opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedById, opt => opt.Ignore());

            CreateMap<UpdateAssessmentScoreDto, AssessmentScore>()
                .ForMember(dest => dest.AssessmentId, opt => opt.Ignore())
                .ForMember(dest => dest.Assessment, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedById, opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedById, opt => opt.Ignore());

            // CaseNote to CaseNoteDto mapping (entity to DTO)
            CreateMap<CaseNote, CaseNoteDto>()
            .ForMember(dest => dest.Author, opt => opt.MapFrom(src => src.Author))
            .ForMember(dest => dest.CaseNumber, opt => opt.MapFrom(src => src.Case.CaseNumber))
            .ForMember(dest => dest.AssignedToName, opt => opt.MapFrom(src =>
                src.AssignedTo != null ? $"{src.AssignedTo.FirstName} {src.AssignedTo.LastName}" : ""))
            .ForMember(dest => dest.ApprovedByName, opt => opt.MapFrom(src =>
                src.ApprovedBy != null ? $"{src.ApprovedBy.FirstName} {src.ApprovedBy.LastName}" : ""))
            .ForMember(dest => dest.RelatedPersonName, opt => opt.MapFrom(src =>
                src.RelatedPerson != null ? $"{src.RelatedPerson.FirstName} {src.RelatedPerson.LastName}" : ""))
            .ForMember(dest => dest.Documents, opt => opt.MapFrom(src => src.CaseNoteDocuments))
            .ForMember(dest => dest.Comments, opt => opt.MapFrom(src => src.Comments.Where(c => c.ParentCommentId == null)))
            // Map entity properties to DTO properties
            .ForMember(dest => dest.Title, opt => opt.MapFrom(src => src.Title))
            .ForMember(dest => dest.Content, opt => opt.MapFrom(src => src.Content))
            .ForMember(dest => dest.Type, opt => opt.MapFrom(src => src.NoteType)) // Map entity.NoteType to DTO.Type
            .ForMember(dest => dest.NoteType, opt => opt.MapFrom(src => src.NoteType)) // Map entity.NoteType to DTO.NoteType
            .ForMember(dest => dest.IsConfidential, opt => opt.MapFrom(src => src.IsConfidential))
            .ForMember(dest => dest.Priority, opt => opt.MapFrom(src => src.Priority))
            .ForMember(dest => dest.FollowUpDate, opt => opt.MapFrom(src => src.FollowUpDate))
            .ForMember(dest => dest.AssignedToId, opt => opt.MapFrom(src => src.AssignedToId))
            .ForMember(dest => dest.RequiresApproval, opt => opt.MapFrom(src => src.RequiresApproval))
            .ForMember(dest => dest.IsApproved, opt => opt.MapFrom(src => src.ApprovedDate.HasValue)) // Compute IsApproved from ApprovedDate
            .ForMember(dest => dest.ApprovedById, opt => opt.MapFrom(src => src.ApprovedById))
            .ForMember(dest => dest.ApprovedDate, opt => opt.MapFrom(src => src.ApprovedDate))
            // Properties that entity doesn't have - set defaults
            .ForMember(dest => dest.Tags, opt => opt.MapFrom(src => string.Empty)) // Entity doesn't have Tags
            .ForMember(dest => dest.IsFollowUpComplete, opt => opt.MapFrom(src => false));

            // CreateCaseNoteDto to CaseNote mapping
            CreateMap<CreateCaseNoteDto, CaseNote>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.AuthorId, opt => opt.Ignore()) // Set by service layer
                .ForMember(dest => dest.Title, opt => opt.MapFrom(src => src.Title))
                .ForMember(dest => dest.Content, opt => opt.MapFrom(src => src.Content))
                .ForMember(dest => dest.NoteType, opt => opt.MapFrom(src => src.NoteType)) // Use NoteType from DTO
                .ForMember(dest => dest.Priority, opt => opt.MapFrom(src => src.Priority))
                .ForMember(dest => dest.IsConfidential, opt => opt.MapFrom(src => src.IsConfidential))
                .ForMember(dest => dest.FollowUpDate, opt => opt.MapFrom(src => src.FollowUpDate))
                .ForMember(dest => dest.AssignedToId, opt => opt.MapFrom(src => src.AssignedToId))
                .ForMember(dest => dest.RequiresApproval, opt => opt.MapFrom(src => src.RequiresApproval))
                .ForMember(dest => dest.RelatedPersonId, opt => opt.MapFrom(src => src.RelatedPersonId))
                .ForMember(dest => dest.RelatedServiceReferralId, opt => opt.MapFrom(src => src.RelatedServiceReferralId))
                .ForMember(dest => dest.RelatedAssessmentId, opt => opt.MapFrom(src => src.RelatedAssessmentId))
                // Set default values for entity properties
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => "Draft"))
                .ForMember(dest => dest.IsTemplate, opt => opt.MapFrom(src => false))
                // Properties not in DTO - ignore or set defaults
                .ForMember(dest => dest.ApprovedDate, opt => opt.Ignore())
                .ForMember(dest => dest.ApprovedById, opt => opt.Ignore())
                .ForMember(dest => dest.ApprovalNotes, opt => opt.Ignore())
                .ForMember(dest => dest.TemplateCategory, opt => opt.Ignore())
                // Navigation properties - ignore
                .ForMember(dest => dest.Case, opt => opt.Ignore())
                .ForMember(dest => dest.Author, opt => opt.Ignore())
                .ForMember(dest => dest.AssignedTo, opt => opt.Ignore())
                .ForMember(dest => dest.ApprovedBy, opt => opt.Ignore())
                .ForMember(dest => dest.RelatedPerson, opt => opt.Ignore())
                .ForMember(dest => dest.RelatedServiceReferral, opt => opt.Ignore())
                .ForMember(dest => dest.RelatedAssessment, opt => opt.Ignore())
                .ForMember(dest => dest.CaseNoteDocuments, opt => opt.Ignore())
                .ForMember(dest => dest.Comments, opt => opt.Ignore())
                // Base entity properties - ignore
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedById, opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedById, opt => opt.Ignore());

            // UpdateCaseNoteDto to CaseNote mapping
            CreateMap<UpdateCaseNoteDto, CaseNote>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.CaseId, opt => opt.Ignore())
                .ForMember(dest => dest.AuthorId, opt => opt.Ignore())
                .ForMember(dest => dest.Title, opt => opt.MapFrom(src => src.Title))
                .ForMember(dest => dest.Content, opt => opt.MapFrom(src => src.Content))
                .ForMember(dest => dest.NoteType, opt => opt.MapFrom(src => src.NoteType)) // Use NoteType from DTO
                .ForMember(dest => dest.Priority, opt => opt.MapFrom(src => src.Priority))
                .ForMember(dest => dest.IsConfidential, opt => opt.MapFrom(src => src.IsConfidential))
                .ForMember(dest => dest.FollowUpDate, opt => opt.MapFrom(src => src.FollowUpDate))
                .ForMember(dest => dest.AssignedToId, opt => opt.MapFrom(src => src.AssignedToId))
                // Properties not directly updatable via this DTO
                .ForMember(dest => dest.Status, opt => opt.Ignore())
                .ForMember(dest => dest.RequiresApproval, opt => opt.Ignore())
                .ForMember(dest => dest.ApprovedDate, opt => opt.Ignore())
                .ForMember(dest => dest.ApprovedById, opt => opt.Ignore())
                .ForMember(dest => dest.ApprovalNotes, opt => opt.Ignore())
                .ForMember(dest => dest.IsTemplate, opt => opt.Ignore())
                .ForMember(dest => dest.TemplateCategory, opt => opt.Ignore())
                .ForMember(dest => dest.RelatedPersonId, opt => opt.Ignore())
                .ForMember(dest => dest.RelatedServiceReferralId, opt => opt.Ignore())
                .ForMember(dest => dest.RelatedAssessmentId, opt => opt.Ignore())
                // Navigation properties - ignore
                .ForMember(dest => dest.Case, opt => opt.Ignore())
                .ForMember(dest => dest.Author, opt => opt.Ignore())
                .ForMember(dest => dest.AssignedTo, opt => opt.Ignore())
                .ForMember(dest => dest.ApprovedBy, opt => opt.Ignore())
                .ForMember(dest => dest.RelatedPerson, opt => opt.Ignore())
                .ForMember(dest => dest.RelatedServiceReferral, opt => opt.Ignore())
                .ForMember(dest => dest.RelatedAssessment, opt => opt.Ignore())
                .ForMember(dest => dest.CaseNoteDocuments, opt => opt.Ignore())
                .ForMember(dest => dest.Comments, opt => opt.Ignore())
                // Base entity properties - ignore
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedById, opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedById, opt => opt.Ignore());

            // CaseNoteDocument to CaseNoteDocumentDto mapping
            CreateMap<CaseNoteDocument, CaseNoteDocumentDto>()
                .ForMember(dest => dest.DocumentName, opt => opt.MapFrom(src => src.DocumentName))
                .ForMember(dest => dest.DocumentType, opt => opt.MapFrom(src => src.FileType)) // Entity: FileType -> DTO: DocumentType
                .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.Description))
                .ForMember(dest => dest.FilePath, opt => opt.MapFrom(src => src.FilePath))
                .ForMember(dest => dest.FileSizeBytes, opt => opt.MapFrom(src => src.FileSize)) // Entity: FileSize -> DTO: FileSizeBytes
                .ForMember(dest => dest.ContentType, opt => opt.MapFrom(src => src.ContentType))
                .ForMember(dest => dest.IsConfidential, opt => opt.MapFrom(src => false)) // Entity doesn't have this, set default
                .ForMember(dest => dest.UploadedByName, opt => opt.MapFrom(src =>
                    src.UploadedBy != null ? $"{src.UploadedBy.FirstName} {src.UploadedBy.LastName}" : ""));

            // CreateCaseNoteDocumentDto to CaseNoteDocument mapping
            CreateMap<CreateCaseNoteDocumentDto, CaseNoteDocument>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.CaseNoteId, opt => opt.Ignore()) // Set by service layer
                .ForMember(dest => dest.DocumentName, opt => opt.MapFrom(src => src.DocumentName))
                .ForMember(dest => dest.FileType, opt => opt.MapFrom(src => src.DocumentType)) // DTO: DocumentType -> Entity: FileType
                .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.Description))
                .ForMember(dest => dest.UploadedById, opt => opt.Ignore()) // Set by service layer
                                                                           // Properties set during file upload process
                .ForMember(dest => dest.FilePath, opt => opt.Ignore()) // Set during upload
                .ForMember(dest => dest.FileSize, opt => opt.Ignore()) // Set during upload
                .ForMember(dest => dest.ContentType, opt => opt.Ignore()) // Set during upload
                .ForMember(dest => dest.FileHash, opt => opt.Ignore()) // Computed during upload
                .ForMember(dest => dest.IsUploaded, opt => opt.MapFrom(src => false)) // Initially false
                .ForMember(dest => dest.UploadedDate, opt => opt.Ignore()) // Set when upload completes
                                                                           // Navigation properties - ignore
                .ForMember(dest => dest.CaseNote, opt => opt.Ignore())
                .ForMember(dest => dest.UploadedBy, opt => opt.Ignore())
                // Base entity properties - ignore
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedById, opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedById, opt => opt.Ignore());

            // CaseNoteComment to CaseNoteCommentDto mapping
            CreateMap<CaseNoteComment, CaseNoteCommentDto>()
                .ForMember(dest => dest.Content, opt => opt.MapFrom(src => src.Content))
                .ForMember(dest => dest.AuthorId, opt => opt.MapFrom(src => src.AuthorId))
                .ForMember(dest => dest.AuthorName, opt => opt.MapFrom(src =>
                    $"{src.Author.FirstName} {src.Author.LastName}"))
                .ForMember(dest => dest.ParentCommentId, opt => opt.MapFrom(src => src.ParentCommentId))
                .ForMember(dest => dest.IsEdited, opt => opt.MapFrom(src => src.IsEdited))
                .ForMember(dest => dest.EditedDate, opt => opt.MapFrom(src => src.EditedDate))
                .ForMember(dest => dest.Replies, opt => opt.MapFrom(src => src.Replies));

            // CreateCaseNoteCommentDto to CaseNoteComment mapping
            CreateMap<CreateCaseNoteCommentDto, CaseNoteComment>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.CaseNoteId, opt => opt.Ignore()) // Set by service layer
                .ForMember(dest => dest.AuthorId, opt => opt.Ignore()) // Set by service layer (current user)
                .ForMember(dest => dest.Content, opt => opt.MapFrom(src => src.Content))
                .ForMember(dest => dest.ParentCommentId, opt => opt.MapFrom(src => src.ParentCommentId))
                .ForMember(dest => dest.IsEdited, opt => opt.MapFrom(src => false))
                .ForMember(dest => dest.EditedDate, opt => opt.Ignore())
                .ForMember(dest => dest.EditReason, opt => opt.Ignore())
                // Navigation properties - ignore
                .ForMember(dest => dest.CaseNote, opt => opt.Ignore())
                .ForMember(dest => dest.Author, opt => opt.Ignore())
                .ForMember(dest => dest.ParentComment, opt => opt.Ignore())
                .ForMember(dest => dest.Replies, opt => opt.Ignore())
                // Base entity properties - ignore
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedById, opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedById, opt => opt.Ignore());

            // UpdateCaseNoteCommentDto to CaseNoteComment mapping
            CreateMap<UpdateCaseNoteCommentDto, CaseNoteComment>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.CaseNoteId, opt => opt.Ignore())
                .ForMember(dest => dest.AuthorId, opt => opt.Ignore())
                .ForMember(dest => dest.Content, opt => opt.MapFrom(src => src.Content))
                .ForMember(dest => dest.ParentCommentId, opt => opt.Ignore())
                .ForMember(dest => dest.IsEdited, opt => opt.MapFrom(src => true))
                .ForMember(dest => dest.EditedDate, opt => opt.MapFrom(src => DateTime.UtcNow))
                .ForMember(dest => dest.EditReason, opt => opt.MapFrom(src => "Content updated"))
                // Navigation properties - ignore
                .ForMember(dest => dest.CaseNote, opt => opt.Ignore())
                .ForMember(dest => dest.Author, opt => opt.Ignore())
                .ForMember(dest => dest.ParentComment, opt => opt.Ignore())
                .ForMember(dest => dest.Replies, opt => opt.Ignore())
                // Base entity properties - ignore
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedById, opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedById, opt => opt.Ignore());

            // CaseDocument to CaseDocumentDto mapping
            CreateMap<CaseDocument, CaseDocumentDto>()
            .ForMember(dest => dest.CaseNumber, opt => opt.MapFrom(src => src.Case.CaseNumber))
            .ForMember(dest => dest.DocumentName, opt => opt.MapFrom(src => src.DocumentName))
            .ForMember(dest => dest.DocumentType, opt => opt.MapFrom(src => src.DocumentType)) // Direct enum mapping
            .ForMember(dest => dest.Category, opt => opt.MapFrom(src => src.Category)) // Direct enum mapping
            .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.Description))
            .ForMember(dest => dest.FilePath, opt => opt.MapFrom(src => src.FilePath))
            .ForMember(dest => dest.FileSizeBytes, opt => opt.MapFrom(src => src.FileSizeBytes)) // Direct mapping now
            .ForMember(dest => dest.ContentType, opt => opt.MapFrom(src => src.ContentType))
            .ForMember(dest => dest.IsConfidential, opt => opt.MapFrom(src => src.IsConfidential)) // Direct mapping now
            .ForMember(dest => dest.RequiresApproval, opt => opt.MapFrom(src => src.RequiresApproval))
            .ForMember(dest => dest.IsApproved, opt => opt.MapFrom(src => src.ApprovedDate.HasValue))
            .ForMember(dest => dest.UploadedByName, opt => opt.MapFrom(src =>
                $"{src.UploadedBy.FirstName} {src.UploadedBy.LastName}"))
            .ForMember(dest => dest.ApprovedByName, opt => opt.MapFrom(src =>
                src.ApprovedBy != null ? $"{src.ApprovedBy.FirstName} {src.ApprovedBy.LastName}" : ""))
            .ForMember(dest => dest.ApprovedDate, opt => opt.MapFrom(src => src.ApprovedDate))
            .ForMember(dest => dest.Version, opt => opt.MapFrom(src => src.Version))
            .ForMember(dest => dest.ExpiryDate, opt => opt.MapFrom(src => src.ExpiryDate))
            .ForMember(dest => dest.Tags, opt => opt.MapFrom(src => src.Tags)) // Direct mapping now
            .ForMember(dest => dest.RelatedPersonName, opt => opt.MapFrom(src =>
                src.RelatedPerson != null ? $"{src.RelatedPerson.FirstName} {src.RelatedPerson.LastName}" : ""));

            // CreateCaseDocumentDto to CaseDocument mapping
            CreateMap<CreateCaseDocumentDto, CaseDocument>()
             .ForMember(dest => dest.Id, opt => opt.Ignore())
             .ForMember(dest => dest.CaseId, opt => opt.MapFrom(src => src.CaseId))
             .ForMember(dest => dest.DocumentName, opt => opt.MapFrom(src => src.DocumentName))
             .ForMember(dest => dest.DocumentType, opt => opt.MapFrom(src => src.DocumentType)) // Direct enum mapping
             .ForMember(dest => dest.Category, opt => opt.MapFrom(src => src.Category)) // Direct enum mapping
             .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.Description))
             .ForMember(dest => dest.IsConfidential, opt => opt.MapFrom(src => src.IsConfidential)) // Direct mapping now
             .ForMember(dest => dest.RequiresApproval, opt => opt.MapFrom(src => src.RequiresApproval))
             .ForMember(dest => dest.ExpiryDate, opt => opt.MapFrom(src => src.ExpiryDate))
             .ForMember(dest => dest.Tags, opt => opt.MapFrom(src => src.Tags)) // Direct mapping now
             .ForMember(dest => dest.RelatedPersonId, opt => opt.MapFrom(src => src.RelatedPersonId))
             .ForMember(dest => dest.RelatedAssessmentId, opt => opt.MapFrom(src => src.RelatedAssessmentId))
             .ForMember(dest => dest.RelatedServiceReferralId, opt => opt.MapFrom(src => src.RelatedServiceReferralId))
             // Properties set during file upload process
             .ForMember(dest => dest.FilePath, opt => opt.Ignore()) // Set during upload
             .ForMember(dest => dest.FileSizeBytes, opt => opt.Ignore()) // Set during upload
             .ForMember(dest => dest.FileType, opt => opt.Ignore()) // Set during upload
             .ForMember(dest => dest.ContentType, opt => opt.Ignore()) // Set during upload
             .ForMember(dest => dest.FileHash, opt => opt.Ignore()) // Computed during upload
             .ForMember(dest => dest.IsUploaded, opt => opt.MapFrom(src => false)) // Initially false
             .ForMember(dest => dest.UploadedDate, opt => opt.Ignore()) // Set when upload completes
             .ForMember(dest => dest.UploadedById, opt => opt.Ignore()) // Set by service layer
                                                                        // Approval properties
             .ForMember(dest => dest.ApprovedById, opt => opt.Ignore())
             .ForMember(dest => dest.ApprovedDate, opt => opt.Ignore())
             .ForMember(dest => dest.ApprovalNotes, opt => opt.Ignore())
             // Default values
             .ForMember(dest => dest.Status, opt => opt.MapFrom(src => "Active"))
             .ForMember(dest => dest.Version, opt => opt.MapFrom(src => "1.0"))
             .ForMember(dest => dest.IsRequired, opt => opt.MapFrom(src => false))
             // Navigation properties - ignore
             .ForMember(dest => dest.Case, opt => opt.Ignore())
             .ForMember(dest => dest.UploadedBy, opt => opt.Ignore())
             .ForMember(dest => dest.ApprovedBy, opt => opt.Ignore())
             .ForMember(dest => dest.RelatedPerson, opt => opt.Ignore())
             .ForMember(dest => dest.RelatedAssessment, opt => opt.Ignore())
             .ForMember(dest => dest.RelatedServiceReferral, opt => opt.Ignore())
             // Base entity properties - ignore
             .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
             .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore())
             .ForMember(dest => dest.CreatedById, opt => opt.Ignore())
             .ForMember(dest => dest.UpdatedById, opt => opt.Ignore());

            // UpdateCaseDocumentDto to CaseDocument mapping
            CreateMap<UpdateCaseDocumentDto, CaseDocument>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.CaseId, opt => opt.Ignore())
                .ForMember(dest => dest.DocumentName, opt => opt.MapFrom(src => src.DocumentName))
                .ForMember(dest => dest.DocumentType, opt => opt.MapFrom(src => src.DocumentType.ToString()))
                .ForMember(dest => dest.Category, opt => opt.MapFrom(src => src.Category.ToString()))
                .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.Description))
                .ForMember(dest => dest.ExpiryDate, opt => opt.MapFrom(src => src.ExpiryDate))
                // Properties that shouldn't be updated via this DTO
                .ForMember(dest => dest.FilePath, opt => opt.Ignore())
                .ForMember(dest => dest.FileSize, opt => opt.Ignore())
                .ForMember(dest => dest.FileType, opt => opt.Ignore())
                .ForMember(dest => dest.ContentType, opt => opt.Ignore())
                .ForMember(dest => dest.FileHash, opt => opt.Ignore())
                .ForMember(dest => dest.IsUploaded, opt => opt.Ignore())
                .ForMember(dest => dest.UploadedDate, opt => opt.Ignore())
                .ForMember(dest => dest.UploadedById, opt => opt.Ignore())
                .ForMember(dest => dest.RequiresApproval, opt => opt.Ignore())
                .ForMember(dest => dest.ApprovedById, opt => opt.Ignore())
                .ForMember(dest => dest.ApprovedDate, opt => opt.Ignore())
                .ForMember(dest => dest.ApprovalNotes, opt => opt.Ignore())
                .ForMember(dest => dest.Status, opt => opt.Ignore())
                .ForMember(dest => dest.Version, opt => opt.Ignore())
                .ForMember(dest => dest.IsRequired, opt => opt.Ignore())
                .ForMember(dest => dest.RelatedPersonId, opt => opt.Ignore())
                .ForMember(dest => dest.RelatedAssessmentId, opt => opt.Ignore())
                .ForMember(dest => dest.RelatedServiceReferralId, opt => opt.Ignore())
                // Navigation properties - ignore
                .ForMember(dest => dest.Case, opt => opt.Ignore())
                .ForMember(dest => dest.UploadedBy, opt => opt.Ignore())
                .ForMember(dest => dest.ApprovedBy, opt => opt.Ignore())
                .ForMember(dest => dest.RelatedPerson, opt => opt.Ignore())
                .ForMember(dest => dest.RelatedAssessment, opt => opt.Ignore())
                .ForMember(dest => dest.RelatedServiceReferral, opt => opt.Ignore())
                // Base entity properties - ignore
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedById, opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedById, opt => opt.Ignore());

            // Case Activity mappings
            CreateMap<CaseActivity, CaseActivityDto>()
                .ForMember(dest => dest.CaseNumber, opt => opt.MapFrom(src => src.Case.CaseNumber))
                .ForMember(dest => dest.PerformedByName, opt => opt.MapFrom(src =>
                    $"{src.PerformedBy.FirstName} {src.PerformedBy.LastName}"))
                .ForMember(dest => dest.AssignedToName, opt => opt.MapFrom(src =>
                    src.AssignedTo != null ? $"{src.AssignedTo.FirstName} {src.AssignedTo.LastName}" : ""))
                .ForMember(dest => dest.RelatedPersonName, opt => opt.MapFrom(src =>
                    src.RelatedPerson != null ? $"{src.RelatedPerson.FirstName} {src.RelatedPerson.LastName}" : ""));

            CreateMap<CreateCaseActivityDto, CaseActivity>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.PerformedById, opt => opt.Ignore())
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => "Planned"))
                .ForMember(dest => dest.CompletedDate, opt => opt.Ignore())
                .ForMember(dest => dest.Outcome, opt => opt.Ignore())
                .ForMember(dest => dest.Case, opt => opt.Ignore())
                .ForMember(dest => dest.PerformedBy, opt => opt.Ignore())
                .ForMember(dest => dest.AssignedTo, opt => opt.Ignore())
                .ForMember(dest => dest.RelatedPerson, opt => opt.Ignore())
                .ForMember(dest => dest.RelatedServiceReferral, opt => opt.Ignore())
                .ForMember(dest => dest.RelatedAssessment, opt => opt.Ignore())
                .ForMember(dest => dest.RelatedCaseNote, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedById, opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedById, opt => opt.Ignore());

            CreateMap<UpdateCaseActivityDto, CaseActivity>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.CaseId, opt => opt.Ignore())
                .ForMember(dest => dest.PerformedById, opt => opt.Ignore())
                .ForMember(dest => dest.RelatedPersonId, opt => opt.Ignore())
                .ForMember(dest => dest.RelatedServiceReferralId, opt => opt.Ignore())
                .ForMember(dest => dest.RelatedAssessmentId, opt => opt.Ignore())
                .ForMember(dest => dest.RelatedCaseNoteId, opt => opt.Ignore())
                .ForMember(dest => dest.Case, opt => opt.Ignore())
                .ForMember(dest => dest.PerformedBy, opt => opt.Ignore())
                .ForMember(dest => dest.AssignedTo, opt => opt.Ignore())
                .ForMember(dest => dest.RelatedPerson, opt => opt.Ignore())
                .ForMember(dest => dest.RelatedServiceReferral, opt => opt.Ignore())
                .ForMember(dest => dest.RelatedAssessment, opt => opt.Ignore())
                .ForMember(dest => dest.RelatedCaseNote, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedById, opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedById, opt => opt.Ignore());

            // DataPermission mappings - corrected to match actual entity structure
            CreateMap<DataPermission, DataPermissionDto>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.PersonId, opt => opt.MapFrom(src => src.EntityId)) // Map EntityId to PersonId
                .ForMember(dest => dest.OrganizationId, opt => opt.MapFrom(src => src.OrganizationId))
                .ForMember(dest => dest.Organization, opt => opt.MapFrom(src => src.Organization))
                .ForMember(dest => dest.UserId, opt => opt.MapFrom(src => src.UserId))
                .ForMember(dest => dest.User, opt => opt.MapFrom(src => src.User))
                .ForMember(dest => dest.PermissionType, opt => opt.MapFrom(src => src.Permission))
                .ForMember(dest => dest.GrantedDate, opt => opt.MapFrom(src => src.GrantedDate))
                .ForMember(dest => dest.ExpiryDate, opt => opt.MapFrom(src => src.ExpiryDate))
                .ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => src.IsActive))
                .ForMember(dest => dest.GrantedByUserId, opt => opt.Ignore()) // No direct mapping available
                .ForMember(dest => dest.GrantedByUser, opt => opt.Ignore()) // No navigation property available
                .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => src.CreatedAt))
                .ForMember(dest => dest.DataCategories, opt => opt.Ignore()) // Will be handled in AfterMap
                .ForMember(dest => dest.Purpose, opt => opt.MapFrom(src => src.Reason ?? string.Empty))
                .ForMember(dest => dest.LegalBasis, opt => opt.Ignore()) // Not available in entity
                .ForMember(dest => dest.CanWithdraw, opt => opt.MapFrom(src => true)) // Default value
                .ForMember(dest => dest.WithdrawnDate, opt => opt.Ignore()) // Not available in entity
                .ForMember(dest => dest.WithdrawalReason, opt => opt.Ignore()) // Not available in entity
                .ForMember(dest => dest.RequiresReconfirmation, opt => opt.MapFrom(src => false)) // Default value
                .ForMember(dest => dest.LastReconfirmed, opt => opt.Ignore()) // Not available in entity
                .ForMember(dest => dest.ConsentMethod, opt => opt.Ignore()) // Not available in entity
                .ForMember(dest => dest.ConsentEvidence, opt => opt.Ignore()) // Not available in entity
                .AfterMap((src, dest) =>
                {
                    // Handle Conditions JSON deserialization for DataCategories
                    try
                    {
                        if (!string.IsNullOrEmpty(src.Conditions))
                        {
                            var conditionsDict = JsonSerializer.Deserialize<Dictionary<string, object>>(src.Conditions);
                            if (conditionsDict != null && conditionsDict.ContainsKey("DataCategories"))
                            {
                                if (conditionsDict["DataCategories"] is JsonElement element && element.ValueKind == JsonValueKind.Array)
                                {
                                    dest.DataCategories = element.EnumerateArray()
                                        .Select(x => x.GetString() ?? string.Empty)
                                        .Where(x => !string.IsNullOrEmpty(x))
                                        .ToList();
                                }
                                else if (conditionsDict["DataCategories"] is string categoriesString)
                                {
                                    dest.DataCategories = JsonSerializer.Deserialize<List<string>>(categoriesString) ?? new List<string>();
                                }
                            }
                        }

                        if (dest.DataCategories.Count == 0)
                        {
                            dest.DataCategories = new List<string>();
                        }
                    }
                    catch (JsonException)
                    {
                        dest.DataCategories = new List<string>();
                    }
                });

            CreateMap<CreateDataPermissionDto, DataPermission>()
            .ForMember(dest => dest.Id, opt => opt.Ignore()) // Generated by database
            .ForMember(dest => dest.EntityType, opt => opt.MapFrom(src => "Person")) // Assuming it's always Person
            .ForMember(dest => dest.EntityId, opt => opt.MapFrom(src => src.PersonId))
            .ForMember(dest => dest.UserId, opt => opt.MapFrom(src => src.UserId ?? Guid.Empty))
            .ForMember(dest => dest.OrganizationId, opt => opt.MapFrom(src => src.OrganizationId))
            .ForMember(dest => dest.Permission, opt => opt.MapFrom(src => src.PermissionType))
            .ForMember(dest => dest.GrantedBy, opt => opt.Ignore()) // Set by application logic
            .ForMember(dest => dest.GrantedDate, opt => opt.MapFrom(src => DateTime.UtcNow))
            .ForMember(dest => dest.ExpiryDate, opt => opt.MapFrom(src => src.ExpiryDate))
            .ForMember(dest => dest.Reason, opt => opt.MapFrom(src => src.Purpose))
            .ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => true))
            .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => DateTime.UtcNow))
            .ForMember(dest => dest.UpdatedAt, opt => opt.MapFrom(src => DateTime.UtcNow))
            .ForMember(dest => dest.Conditions, opt => opt.Ignore()) // Will be handled in AfterMap
            .AfterMap((src, dest) =>
            {
                // Serialize additional data to Conditions JSON
                var conditions = new Dictionary<string, object>
                {
                    ["DataCategories"] = src.DataCategories,
                    ["LegalBasis"] = src.LegalBasis,
                    ["ConsentMethod"] = src.ConsentMethod,
                    ["ConsentEvidence"] = src.ConsentEvidence,
                    ["RequiresReconfirmation"] = src.RequiresReconfirmation
                };

                dest.Conditions = JsonSerializer.Serialize(conditions);
            });

            CreateMap<UpdateDataPermissionDto, DataPermission>()
            .ForMember(dest => dest.Id, opt => opt.Ignore()) // Don't update ID
            .ForMember(dest => dest.EntityType, opt => opt.Ignore()) // Don't change entity type
            .ForMember(dest => dest.EntityId, opt => opt.Ignore()) // Don't change entity ID
            .ForMember(dest => dest.UserId, opt => opt.MapFrom(src => src.UserId ?? Guid.Empty))
            .ForMember(dest => dest.OrganizationId, opt => opt.MapFrom(src => src.OrganizationId))
            .ForMember(dest => dest.Permission, opt => opt.MapFrom(src => src.PermissionType))
            .ForMember(dest => dest.GrantedBy, opt => opt.Ignore()) // Don't change granted by
            .ForMember(dest => dest.GrantedDate, opt => opt.Ignore()) // Don't change granted date
            .ForMember(dest => dest.ExpiryDate, opt => opt.MapFrom(src => src.ExpiryDate))
            .ForMember(dest => dest.Reason, opt => opt.MapFrom(src => src.Purpose))
            .ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => src.IsActive))
            .ForMember(dest => dest.CreatedAt, opt => opt.Ignore()) // Don't change created date
            .ForMember(dest => dest.UpdatedAt, opt => opt.MapFrom(src => DateTime.UtcNow))
            .ForMember(dest => dest.Conditions, opt => opt.Ignore()) // Will be handled in AfterMap
            .AfterMap((src, dest) =>
            {
                // Serialize additional data to Conditions JSON
                var conditions = new Dictionary<string, object>
                {
                    ["DataCategories"] = src.DataCategories,
                    ["LegalBasis"] = src.LegalBasis,
                    ["RequiresReconfirmation"] = src.RequiresReconfirmation
                };

                dest.Conditions = JsonSerializer.Serialize(conditions);
            });

            // User mappings - fixed entity reference (ApplicationUser vs User)
            CreateMap<ApplicationUser, UserDto>()
                .ForMember(dest => dest.Role, opt => opt.MapFrom(src => src.Role.ToString()))
                .ForMember(dest => dest.Organization, opt => opt.MapFrom(src => src.Organization));

            CreateMap<ApplicationUser, UserSummaryDto>()
                .ForMember(dest => dest.FirstName, opt => opt.MapFrom(src => src.FirstName ?? string.Empty))
                .ForMember(dest => dest.LastName, opt => opt.MapFrom(src => src.LastName ?? string.Empty))
                .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.Email ?? string.Empty))
                .ForMember(dest => dest.Role, opt => opt.MapFrom(src => src.Role.ToString()))
                .ForMember(dest => dest.OrganizationName, opt => opt.MapFrom(src =>
                    src.Organization != null ? src.Organization.Name : string.Empty));

            // RegisterUserDto to ApplicationUser mapping - corrected
            CreateMap<RegisterUserDto, ApplicationUser>()
                .ForMember(dest => dest.Id, opt => opt.Ignore()) // Generated by Identity
                .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.Email))
                .ForMember(dest => dest.NormalizedUserName, opt => opt.MapFrom(src => src.Email.ToUpper()))
                .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.Email))
                .ForMember(dest => dest.NormalizedEmail, opt => opt.MapFrom(src => src.Email.ToUpper()))
                .ForMember(dest => dest.EmailConfirmed, opt => opt.MapFrom(src => true))
                .ForMember(dest => dest.FirstName, opt => opt.MapFrom(src => src.FirstName))
                .ForMember(dest => dest.LastName, opt => opt.MapFrom(src => src.LastName))
                .ForMember(dest => dest.PhoneNumber, opt => opt.MapFrom(src => src.PhoneNumber))
                .ForMember(dest => dest.OrganizationId, opt => opt.MapFrom(src => src.OrganizationId))
                .ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => true))
                .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => DateTime.UtcNow))
                .ForMember(dest => dest.LastLogin, opt => opt.Ignore()) // Set when user logs in
                .ForMember(dest => dest.Role, opt => opt.Ignore()) // Will be handled in AfterMap
                .ForMember(dest => dest.Organization, opt => opt.Ignore()) // Navigation property
                .ForMember(dest => dest.AssignedCases, opt => opt.Ignore()) // Navigation property
                                                                            // Identity properties to ignore
                .ForMember(dest => dest.PasswordHash, opt => opt.Ignore()) // Handled by Identity
                .ForMember(dest => dest.SecurityStamp, opt => opt.Ignore()) // Handled by Identity
                .ForMember(dest => dest.ConcurrencyStamp, opt => opt.Ignore()) // Handled by Identity
                .ForMember(dest => dest.PhoneNumberConfirmed, opt => opt.Ignore()) // Default false
                .ForMember(dest => dest.TwoFactorEnabled, opt => opt.Ignore()) // Default false
                .ForMember(dest => dest.LockoutEnd, opt => opt.Ignore()) // Default null
                .ForMember(dest => dest.LockoutEnabled, opt => opt.Ignore()) // Default false
                .ForMember(dest => dest.AccessFailedCount, opt => opt.Ignore()) // Default 0
                .AfterMap((src, dest) =>
                {
                    // Parse Role from string to enum
                    if (Enum.TryParse<UserRole>(src.Role, true, out var roleEnum))
                    {
                        dest.Role = roleEnum;
                    }
                    else
                    {
                        // Default to a safe role if parsing fails
                        dest.Role = UserRole.SocialWorker; // Adjust based on your enum values
                    }
                });

            // Organization mappings
            CreateMap<Organization, OrganizationDto>()
                .ForMember(dest => dest.Type, opt => opt.MapFrom(src => src.OrganizationType.ToString()))
                .ForMember(dest => dest.Province, opt => opt.MapFrom(src =>
                    src.Province.HasValue ? src.Province.ToString() : string.Empty)) // Fixed Province mapping
                .ForMember(dest => dest.District, opt => opt.MapFrom(src => src.District ?? string.Empty))
                .ForMember(dest => dest.Municipality, opt => opt.MapFrom(src => src.Municipality ?? string.Empty))
                .ForMember(dest => dest.RegistrationNumber, opt => opt.MapFrom(src => src.RegistrationNumber ?? string.Empty))
                .ForMember(dest => dest.ContactEmail, opt => opt.MapFrom(src => src.ContactEmail))
                .ForMember(dest => dest.ContactPhone, opt => opt.MapFrom(src => src.ContactPhone))
                .ForMember(dest => dest.Users, opt => opt.MapFrom(src => src.Users ?? new List<ApplicationUser>()))
                .ForMember(dest => dest.Services, opt => opt.MapFrom(src =>
                    src.Services != null ? src.Services.Where(s => s.IsActive) : new List<Service>()));

            CreateMap<Organization, OrganizationSummaryDto>()
                .ForMember(dest => dest.Type, opt => opt.MapFrom(src => src.OrganizationType.ToString()))
                .ForMember(dest => dest.Province, opt => opt.MapFrom(src =>
                    src.Province.HasValue ? src.Province.ToString() : string.Empty)) // Fixed Province mapping
                .ForMember(dest => dest.ContactEmail, opt => opt.MapFrom(src => src.ContactEmail))
                .ForMember(dest => dest.ContactPhone, opt => opt.MapFrom(src => src.ContactPhone));

            // Person to PersonDto mapping - corrected property mismatches
            CreateMap<Person, PersonDto>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.FirstName, opt => opt.MapFrom(src => src.FirstName))
                .ForMember(dest => dest.LastName, opt => opt.MapFrom(src => src.LastName))
                .ForMember(dest => dest.DateOfBirth, opt => opt.MapFrom(src => src.DateOfBirth))
                .ForMember(dest => dest.Gender, opt => opt.MapFrom(src => src.Gender.HasValue ? src.Gender.ToString() : null))
                .ForMember(dest => dest.Phone, opt => opt.MapFrom(src => src.PhoneNumber)) // Entity has PhoneNumber, DTO has Phone
                .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.Email))
                .ForMember(dest => dest.Address, opt => opt.MapFrom(src => src.Address))
                .ForMember(dest => dest.Province, opt => opt.MapFrom(src => src.Province.HasValue ? src.Province.ToString() : null)) // Entity has Province enum, DTO has string
                .ForMember(dest => dest.District, opt => opt.MapFrom(src => src.District))
                .ForMember(dest => dest.Municipality, opt => opt.MapFrom(src => src.Municipality))
                .ForMember(dest => dest.Ward, opt => opt.MapFrom(src => src.Ward))
                .ForMember(dest => dest.ConsentDataSharing, opt => opt.MapFrom(src => src.ConsentDataSharing))
                .ForMember(dest => dest.ConsentTimestamp, opt => opt.MapFrom(src => src.ConsentTimestamp))
                .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => src.CreatedAt))
                .ForMember(dest => dest.UpdatedAt, opt => opt.MapFrom(src => src.UpdatedAt))
                .ForMember(dest => dest.DisabilityProfiles, opt => opt.MapFrom(src => src.DisabilityProfiles))
                .ForMember(dest => dest.ActiveCases, opt => opt.Ignore()) // Will be handled in AfterMap
                .ForMember(dest => dest.EmergencyContact, opt => opt.Ignore()) // Will be handled in AfterMap
                .AfterMap((src, dest) =>
                {
                    // Handle EmergencyContact JSON deserialization
                    try
                    {
                        if (!string.IsNullOrEmpty(src.EmergencyContact))
                        {
                            dest.EmergencyContact = JsonSerializer.Deserialize<Dictionary<string, string>>(src.EmergencyContact);
                        }
                    }
                    catch (JsonException)
                    {
                        dest.EmergencyContact = null;
                    }

                    // Filter active cases from all cases
                    if (src.Cases?.Any() == true)
                    {
                        dest.ActiveCases = src.Cases
                            .Where(c => c.Status == CaseStatus.Open || c.Status == CaseStatus.InProgress) // Adjust based on your enum values
                            .Select(c => new CaseSummaryDto
                            {
                                Id = c.Id,
                                Status = c.Status.ToString(),
                                Priority = c.Priority.ToString(),
                                OpenedDate = c.OpenedDate,
                                UpdatedAt = c.UpdatedAt,
                                PrimaryWorkerName = c.PrimaryWorker != null ? $"{c.PrimaryWorker.FirstName} {c.PrimaryWorker.LastName}" : null,
                                OrganizationName = c.Organization?.Name
                            })
                            .ToList();
                    }
                });

            // CreatePersonDto to Person mapping - corrected property mismatches
            CreateMap<PersonDto, Person>()
                .ForMember(dest => dest.Id, opt => opt.Ignore()) // Generated by database
                .ForMember(dest => dest.FirstName, opt => opt.MapFrom(src => src.FirstName))
                .ForMember(dest => dest.LastName, opt => opt.MapFrom(src => src.LastName))
                .ForMember(dest => dest.IdentityNumber, opt => opt.MapFrom(src => src.IdNumber)) // DTO has IdNumber, Entity has IdentityNumber
                .ForMember(dest => dest.DateOfBirth, opt => opt.MapFrom(src => src.DateOfBirth))
                .ForMember(dest => dest.PhoneNumber, opt => opt.MapFrom(src => src.Phone)) // DTO has Phone, Entity has PhoneNumber
                .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.Email))
                .ForMember(dest => dest.Address, opt => opt.MapFrom(src => src.Address))
                .ForMember(dest => dest.District, opt => opt.MapFrom(src => src.District))
                .ForMember(dest => dest.Municipality, opt => opt.MapFrom(src => src.Municipality))
                .ForMember(dest => dest.Ward, opt => opt.MapFrom(src => src.Ward))
                .ForMember(dest => dest.ConsentDataSharing, opt => opt.MapFrom(src => src.ConsentDataSharing))
                .ForMember(dest => dest.ConsentTimestamp, opt => opt.MapFrom(src => src.ConsentTimestamp))
                .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => DateTime.UtcNow))
                .ForMember(dest => dest.UpdatedAt, opt => opt.MapFrom(src => DateTime.UtcNow))
                .ForMember(dest => dest.CreatedById, opt => opt.Ignore()) // Set by application logic
                .ForMember(dest => dest.UpdatedById, opt => opt.Ignore()) // Set by application logic
                .ForMember(dest => dest.PrimaryDisability, opt => opt.Ignore()) // Set separately or from disability profiles
                .ForMember(dest => dest.EncryptedPersonalData, opt => opt.Ignore()) // Set by application logic
                .ForMember(dest => dest.Gender, opt => opt.Ignore()) // Will be handled in AfterMap
                .ForMember(dest => dest.Province, opt => opt.Ignore()) // Will be handled in AfterMap
                .ForMember(dest => dest.EmergencyContact, opt => opt.Ignore()) // Will be handled in AfterMap
                                                                               // Navigation properties
                .ForMember(dest => dest.DisabilityProfiles, opt => opt.Ignore())
                .ForMember(dest => dest.Cases, opt => opt.Ignore())
                .ForMember(dest => dest.Assessments, opt => opt.Ignore())
                .ForMember(dest => dest.DataPermissions, opt => opt.Ignore())
                .ForMember(dest => dest.Consents, opt => opt.Ignore())
                .AfterMap((src, dest) =>
                {
                    // Handle Gender enum conversion
                    if (!string.IsNullOrEmpty(src.Gender) && Enum.TryParse<Gender>(src.Gender, true, out var genderEnum))
                    {
                        dest.Gender = genderEnum;
                    }

                    // Handle Province enum conversion
                    if (!string.IsNullOrEmpty(src.Province) && Enum.TryParse<Province>(src.Province, true, out var provinceEnum))
                    {
                        dest.Province = provinceEnum;
                    }

                    // Handle EmergencyContact JSON serialization
                    if (src.EmergencyContact != null && src.EmergencyContact.Any())
                    {
                        dest.EmergencyContact = JsonSerializer.Serialize(src.EmergencyContact);
                    }
                });

            // Person to PersonSummaryDto mapping
            CreateMap<Person, PersonSummaryDto>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.FullName, opt => opt.MapFrom(src => $"{src.FirstName} {src.LastName}"))
                .ForMember(dest => dest.Province, opt => opt.MapFrom(src => src.Province.HasValue ? src.Province.ToString() : null))
                .ForMember(dest => dest.LastUpdated, opt => opt.MapFrom(src => src.UpdatedAt))
                .ForMember(dest => dest.ActiveCasesCount, opt => opt.Ignore()) // Will be handled in AfterMap
                .ForMember(dest => dest.DisabilityTypes, opt => opt.Ignore()) // Will be handled in AfterMap
                .AfterMap((src, dest) =>
                {
                    // Count active cases
                    if (src.Cases?.Any() == true)
                    {
                        dest.ActiveCasesCount = src.Cases.Count(c => c.Status == CaseStatus.Open || c.Status == CaseStatus.InProgress);
                    }

                    // Extract disability types from disability profiles
                    if (src.DisabilityProfiles?.Any() == true)
                    {
                        dest.DisabilityTypes = src.DisabilityProfiles
                            .Select(dp => dp.DisabilityType?.ToString() ?? "Unknown")
                            .Distinct()
                            .ToList();
                    }
                });

            // Person to PersonLookupDto mapping
            CreateMap<Person, PersonLookupDto>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.FullName, opt => opt.MapFrom(src => $"{src.FirstName} {src.LastName}"))
                .ForMember(dest => dest.IdNumber, opt => opt.MapFrom(src => src.IdentityNumber)) // Entity has IdentityNumber, DTO has IdNumber
                .ForMember(dest => dest.Province, opt => opt.MapFrom(src => src.Province.HasValue ? src.Province.ToString() : null));


            // Case to CaseDto mapping - corrected property mismatches
            //CreateMap<Case, CaseDto>()
            //    .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
            //    .ForMember(dest => dest.PersonId, opt => opt.MapFrom(src => src.PersonId))
            //    .ForMember(dest => dest.Person, opt => opt.MapFrom(src => src.Person))
            //    .ForMember(dest => dest.PrimaryWorkerId, opt => opt.MapFrom(src => src.PrimaryWorkerId))
            //    .ForMember(dest => dest.PrimaryWorker, opt => opt.MapFrom(src => src.PrimaryWorker))
            //    .ForMember(dest => dest.OrganizationId, opt => opt.MapFrom(src => src.OrganizationId))
            //    .ForMember(dest => dest.Organization, opt => opt.MapFrom(src => src.Organization))
            //    .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status.ToString()))
            //    .ForMember(dest => dest.Priority, opt => opt.MapFrom(src => src.Priority.ToString()))
            //    .ForMember(dest => dest.CaseSummary, opt => opt.MapFrom(src => src.CaseSummary))
            //    .ForMember(dest => dest.OpenedDate, opt => opt.MapFrom(src => src.OpenedDate))
            //    .ForMember(dest => dest.ClosedDate, opt => opt.MapFrom(src => src.ClosedDate))
            //    .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => src.CreatedAt))
            //    .ForMember(dest => dest.UpdatedAt, opt => opt.MapFrom(src => src.UpdatedAt))
            //    .ForMember(dest => dest.Referrals, opt => opt.MapFrom(src => src.ServiceReferrals)) // Entity has ServiceReferrals, DTO has Referrals
            //    .ForMember(dest => dest.Assessments, opt => opt.MapFrom(src => src.Assessments))
            //    .ForMember(dest => dest.Notes, opt => opt.MapFrom(src => src.CaseNotes)) // Entity has CaseNotes, DTO has Notes
            //    .ForMember(dest => dest.Goals, opt => opt.Ignore()) // Will be handled in AfterMap
            //    .AfterMap((src, dest) =>
            //    {
            //        // Handle Goals JSON deserialization
            //        try
            //        {
            //            if (!string.IsNullOrEmpty(src.Goals))
            //            {
            //                dest.Goals = JsonSerializer.Deserialize<List<string>>(src.Goals);
            //            }
            //        }
            //        catch (JsonException)
            //        {
            //            dest.Goals = new List<string>();
            //        }
            //    });

            // Case to CaseSummaryDto mapping
            CreateMap<Case, CaseSummaryDto>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status.ToString()))
                .ForMember(dest => dest.Priority, opt => opt.MapFrom(src => src.Priority.ToString()))
                .ForMember(dest => dest.OpenedDate, opt => opt.MapFrom(src => src.OpenedDate))
                .ForMember(dest => dest.UpdatedAt, opt => opt.MapFrom(src => src.UpdatedAt))
                .ForMember(dest => dest.PrimaryWorkerName, opt => opt.MapFrom(src =>
                    src.PrimaryWorker != null ? $"{src.PrimaryWorker.FirstName} {src.PrimaryWorker.LastName}" : null))
                .ForMember(dest => dest.OrganizationName, opt => opt.MapFrom(src => src.Organization != null ? src.Organization.Name : null));

            CreateMap<CreateCaseRequest, Case>()
           .ForMember(dest => dest.Goals,
            opt => opt.MapFrom(src =>
                src.Goals == null ? string.Empty : string.Join(",", src.Goals)))
           //.ForMember(dest => dest.Status, opt => opt.MapFrom(src =>
           //    Enum.Parse<CaseStatus>(src.Status, true)))
           .ForMember(dest => dest.Priority, opt => opt.MapFrom(src =>
               Enum.Parse<Priority>(src.Priority, true)))
           .ForMember(dest => dest.Title, opt => opt.MapFrom(src =>
               string.IsNullOrWhiteSpace(src.Title) ? "Client support case" : src.Title.Trim()))
           .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.Description))
           .ForMember(dest => dest.OpenedDate, opt => opt.MapFrom(src => DateTime.UtcNow))
           .ForMember(dest => dest.Id, opt => opt.Ignore())
           .ForMember(dest => dest.CaseNumber, opt => opt.Ignore()) // Generated
           .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
           .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore())
           .ForMember(dest => dest.CreatedById, opt => opt.Ignore())
           .ForMember(dest => dest.UpdatedById, opt => opt.Ignore())
           .ForMember(dest => dest.Person, opt => opt.Ignore())
           .ForMember(dest => dest.PrimaryWorker, opt => opt.Ignore())
           .ForMember(dest => dest.Organization, opt => opt.Ignore())
           .ForMember(dest => dest.ServiceReferrals, opt => opt.Ignore())
           .ForMember(dest => dest.Assessments, opt => opt.Ignore())
           .ForMember(dest => dest.CaseNotes, opt => opt.Ignore())
           .ForMember(dest => dest.CaseActivities, opt => opt.Ignore())
           .ForMember(dest => dest.CaseDocuments, opt => opt.Ignore())
           .ForMember(dest => dest.CreatedBy, opt => opt.Ignore())
           .ForMember(dest => dest.UpdatedBy, opt => opt.Ignore());

            CreateMap<UpdateCaseRequest, Case>()
            .ForMember(dest => dest.Goals, opt => opt.MapFrom(src =>
                src.Goals != null && src.Goals.Any()
                    ? string.Join(",", src.Goals.Where(g => !string.IsNullOrWhiteSpace(g)))
                    : null))
            .ForMember(dest => dest.Status, opt => opt.MapFrom(src =>
                string.IsNullOrEmpty(src.Status)
                    ? null
                    : (CaseStatus?)Enum.Parse<CaseStatus>(src.Status, true)))
            .ForMember(dest => dest.Priority, opt => opt.MapFrom(src =>
                string.IsNullOrEmpty(src.Priority)
                    ? null
                    : (Priority?)Enum.Parse<Priority>(src.Priority, true)))
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.PersonId, opt => opt.Ignore())
            .ForMember(dest => dest.CaseNumber, opt => opt.Ignore()) // Don't update case number
            .ForMember(dest => dest.Person, opt => opt.Ignore())
            .ForMember(dest => dest.PrimaryWorker, opt => opt.Ignore())
            .ForMember(dest => dest.Organization, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedById, opt => opt.Ignore())
            .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore())
            .ForMember(dest => dest.UpdatedById, opt => opt.Ignore())
            .ForMember(dest => dest.OpenedDate, opt => opt.Ignore())
            .ForMember(dest => dest.ClosedDate, opt => opt.Ignore())
            .ForMember(dest => dest.ServiceReferrals, opt => opt.Ignore())
            .ForMember(dest => dest.Assessments, opt => opt.Ignore())
            .ForMember(dest => dest.CaseNotes, opt => opt.Ignore())
            .ForMember(dest => dest.CaseActivities, opt => opt.Ignore())
            .ForMember(dest => dest.CaseDocuments, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedBy, opt => opt.Ignore())
            .ForMember(dest => dest.UpdatedBy, opt => opt.Ignore());

            CreateMap<Case, CaseDto>()
            .ForMember(dest => dest.CaseNumber, o => o.MapFrom(src => src.CaseNumber))
            .ForMember(dest => dest.Title, o => o.MapFrom(src => src.Title))
            .ForMember(dest => dest.Description, o => o.MapFrom(src => src.Description))
            .ForMember(dest => dest.Status, o => o.MapFrom(src => src.Status.ToString()))
            .ForMember(dest => dest.Priority, o => o.MapFrom(src => src.Priority.ToString()))
            .ForMember(dest => dest.PersonFullName, o => o.MapFrom(src =>
                src.Person != null ? $"{src.Person.FirstName} {src.Person.LastName}" : string.Empty))
            .ForMember(dest => dest.PrimaryWorkerName, o => o.MapFrom(src =>
                src.PrimaryWorker != null ? $"{src.PrimaryWorker.FirstName} {src.PrimaryWorker.LastName}" : null))
            .ForMember(dest => dest.ServiceReferralsCount, o => o.MapFrom(src =>
                src.ServiceReferrals != null ? src.ServiceReferrals.Count : 0))
            .ForMember(dest => dest.ActiveCasesNotesCount, o => o.MapFrom(src =>
                src.CaseNotes != null ? src.CaseNotes.Count : 0))
            .ForMember(dest => dest.DocumentsCount, o => o.MapFrom(src =>
                src.CaseDocuments != null ? src.CaseDocuments.Count : 0))
            .ForMember(dest => dest.AssessmentsCount, o => o.MapFrom(src =>
                src.Assessments != null ? src.Assessments.Count : 0))
            .ForMember(dest => dest.Goals, o => o.MapFrom(src => src.Goals));


            CreateMap<Case, CaseSummaryDto>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
            .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status.ToString()))
            .ForMember(dest => dest.Priority, opt => opt.MapFrom(src => src.Priority.ToString()))
            .ForMember(dest => dest.OpenedDate, opt => opt.MapFrom(src => src.OpenedDate))
            .ForMember(dest => dest.UpdatedAt, opt => opt.MapFrom(src => src.UpdatedAt))
            .ForMember(dest => dest.PrimaryWorkerName, opt => opt.MapFrom(src =>
                src.PrimaryWorker != null ? $"{src.PrimaryWorker.FirstName} {src.PrimaryWorker.LastName}" : null))
            .ForMember(dest => dest.OrganizationName, opt => opt.MapFrom(src => src.Organization != null ? src.Organization.Name : null));
        }
        private static List<string> SplitGoals(string? goals)
        {
            if (string.IsNullOrWhiteSpace(goals)) return new List<string>();
            // explicit overload; no optional args; trims & drops empties
            return goals.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                        .ToList();
        }
    }
}
