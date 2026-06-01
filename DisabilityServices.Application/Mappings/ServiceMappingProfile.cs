using AutoMapper;
using DisabilityServices.Application.DTOs;
using DisabilityServices.Core.Entities;

namespace DisabilityServices.Application.Mappings
{
    public class ServiceMappingProfile : Profile
    {
        public ServiceMappingProfile()
        {
            // ServiceType mappings
            CreateMap<Core.Entities.ServiceType, ServiceTypeDto>()
                .ForMember(dest => dest.CategoryCount, opt => opt.MapFrom(src =>
                    src.Categories != null ? src.Categories.Count(c => c.IsActive) : 0))
                .ForMember(dest => dest.ServiceCount, opt => opt.MapFrom(src =>
                    src.Services != null ? src.Services.Count(s => s.IsActive) : 0));

            CreateMap<CreateServiceTypeDto, Core.Entities.ServiceType>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.Categories, opt => opt.Ignore())
                .ForMember(dest => dest.Services, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedById, opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedById, opt => opt.Ignore());

            CreateMap<UpdateServiceTypeDto, Core.Entities.ServiceType>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.Categories, opt => opt.Ignore())
                .ForMember(dest => dest.Services, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedById, opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedById, opt => opt.Ignore());

            // Service mappings
            CreateMap<Service, ServiceDto>()
                .ForMember(dest => dest.OrganizationName, opt => opt.MapFrom(src => src.Organization.Name))
                .ForMember(dest => dest.ServiceTypeName, opt => opt.MapFrom(src =>
                    src.ServiceType != null ? src.ServiceType.Name : null))
                .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src =>
                    src.Category != null ? src.Category.Name : null))
                .ForMember(dest => dest.Eligibilities, opt => opt.MapFrom(src => src.ServiceEligibilities));

            CreateMap<CreateServiceDto, Service>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.ProviderOrganizationId, opt => opt.MapFrom(src => src.OrganizationId))
                .ForMember(dest => dest.ProviderOrganization, opt => opt.Ignore())
                .ForMember(dest => dest.ServiceType, opt => opt.Ignore())
                .ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => true))
                .ForMember(dest => dest.CurrentWaitingList, opt => opt.MapFrom(src => 0))
                .ForMember(dest => dest.ServiceEligibilities, opt => opt.Ignore())
                .ForMember(dest => dest.ServiceReferrals, opt => opt.Ignore())
                .ForMember(dest => dest.Organization, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedById, opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedById, opt => opt.Ignore());

            CreateMap<UpdateServiceDto, Service>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.OrganizationId, opt => opt.Ignore())
                .ForMember(dest => dest.ServiceType, opt => opt.Ignore())
                .ForMember(dest => dest.CurrentWaitingList, opt => opt.Ignore())
                .ForMember(dest => dest.ServiceEligibilities, opt => opt.Ignore())
                .ForMember(dest => dest.ServiceReferrals, opt => opt.Ignore())
                .ForMember(dest => dest.Organization, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedById, opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedById, opt => opt.Ignore());

            // Service Eligibility mappings
            CreateMap<ServiceEligibility, ServiceEligibilityDto>();

            CreateMap<CreateServiceEligibilityDto, ServiceEligibility>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.ServiceId, opt => opt.Ignore())
                .ForMember(dest => dest.Service, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedById, opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedById, opt => opt.Ignore());

            CreateMap<UpdateServiceEligibilityDto, ServiceEligibility>()
                .ForMember(dest => dest.ServiceId, opt => opt.Ignore())
                .ForMember(dest => dest.Service, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedById, opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedById, opt => opt.Ignore());

            // Service Referral mappings
            CreateMap<ServiceReferral, ServiceReferralDto>()
                .ForMember(dest => dest.CaseNumber, opt => opt.MapFrom(src => src.Case.CaseNumber))
                .ForMember(dest => dest.PersonName, opt => opt.MapFrom(src =>
                    $"{src.Case.Person.FirstName} {src.Case.Person.LastName}"))
                .ForMember(dest => dest.ServiceName, opt => opt.MapFrom(src => src.Service.Name))
                .ForMember(dest => dest.OrganizationName, opt => opt.MapFrom(src => src.ReceivingOrganization != null ? src.ReceivingOrganization.Name : src.Service.Organization.Name))
                .ForMember(dest => dest.ReceivingOrganizationId, opt => opt.MapFrom(src => src.ReceivingOrganizationId ?? src.Service.ProviderOrganizationId))
                .ForMember(dest => dest.ReceivingOrganization, opt => opt.MapFrom(src => src.ReceivingOrganization ?? src.Service.ProviderOrganization))
                .ForMember(dest => dest.ReferredByName, opt => opt.MapFrom(src =>
                    $"{src.ReferredBy.FirstName} {src.ReferredBy.LastName}"));

            CreateMap<CreateServiceReferralDto, ServiceReferral>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.ReferredById, opt => opt.Ignore())
                .ForMember(dest => dest.ReferralDate, opt => opt.Ignore())
                .ForMember(dest => dest.Status, opt => opt.Ignore())
                .ForMember(dest => dest.ConsentDate, opt => opt.Ignore())
                .ForMember(dest => dest.CompletedDate, opt => opt.Ignore())
                .ForMember(dest => dest.Outcome, opt => opt.MapFrom(src => string.Empty))
                .ForMember(dest => dest.Case, opt => opt.Ignore())
                .ForMember(dest => dest.Service, opt => opt.Ignore())
                .ForMember(dest => dest.ReferredBy, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedById, opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedById, opt => opt.Ignore());

            CreateMap<UpdateServiceReferralDto, ServiceReferral>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.CaseId, opt => opt.Ignore())
                .ForMember(dest => dest.ServiceId, opt => opt.Ignore())
                .ForMember(dest => dest.ReferredById, opt => opt.Ignore())
                .ForMember(dest => dest.ReferralDate, opt => opt.Ignore())
                .ForMember(dest => dest.ReferralReason, opt => opt.Ignore())
                .ForMember(dest => dest.ConsentProvided, opt => opt.Ignore())
                .ForMember(dest => dest.ConsentDate, opt => opt.Ignore())
                .ForMember(dest => dest.Case, opt => opt.Ignore())
                .ForMember(dest => dest.Service, opt => opt.Ignore())
                .ForMember(dest => dest.ReferredBy, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedById, opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedById, opt => opt.Ignore());
        }
    }
}
