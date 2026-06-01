using AutoMapper;
using DisabilityServices.Core.Entities;
using DisabilityServices.Core.Enums;

namespace DisabilityServices.Application.DTOs.Mappings
{
    public class VisitMappingProfile : Profile
    {
        public VisitMappingProfile()
        {
            CreateMap<Visit, VisitDto>()
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status.ToString()))
                .ForMember(dest => dest.NextAction, opt => opt.MapFrom(src => src.NextAction.ToString()))
                .ForMember(dest => dest.PersonName, opt => opt.MapFrom(src =>
                    src.Person != null ? $"{src.Person.FirstName} {src.Person.LastName}" : string.Empty))
                .ForMember(dest => dest.CaseNumber, opt => opt.MapFrom(src =>
                    src.Case != null ? src.Case.CaseNumber : string.Empty))
                .ForMember(dest => dest.ServiceName, opt => opt.MapFrom(src =>
                    src.Service != null ? src.Service.Name : null))
                .ForMember(dest => dest.ServiceTypeName, opt => opt.MapFrom(src =>
                    src.ServiceType != null ? src.ServiceType.Name : null));

            CreateMap<Visit, VisitSummaryDto>()
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status.ToString()))
                .ForMember(dest => dest.NextAction, opt => opt.MapFrom(src => src.NextAction.ToString()))
                .ForMember(dest => dest.PersonName, opt => opt.MapFrom(src =>
                    src.Person != null ? $"{src.Person.FirstName} {src.Person.LastName}" : string.Empty))
                .ForMember(dest => dest.ServiceTypeName, opt => opt.MapFrom(src =>
                    src.ServiceType != null ? src.ServiceType.Name : null));
        }
    }
}
