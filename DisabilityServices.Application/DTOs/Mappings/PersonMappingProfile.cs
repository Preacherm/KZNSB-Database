using AutoMapper;
using DisabilityServices.Core.Entities;
using DisabilityServices.Application.DTOs;
using DisabilityServices.Application.DTOs.Request;
using System;
using System.Linq;
using DisabilityServices.Core.Enums;
using System.Text.Json;

namespace DisabilityServices.Application.DTOs.Mappings
{
    public class PersonMappingProfile : Profile
    {
        public PersonMappingProfile()
        {
            // ===== Entity -> DTO =====
            CreateMap<Person, PersonDto>()
                // renamed props
                .ForMember(d => d.IdNumber, o => o.MapFrom(s => s.IdentityNumber))
                .ForMember(d => d.Phone, o => o.MapFrom(s => s.PhoneNumber))

                // simple props (pass-through)
                .ForMember(d => d.Title, o => o.MapFrom(s => s.Title))

                // nullable enums -> strings (null-safe)
                .ForMember(d => d.Gender, o => o.MapFrom(s => s.Gender.HasValue ? s.Gender.Value.ToString() : null))
                .ForMember(d => d.Race, o => o.MapFrom(s => s.Race.HasValue ? s.Race.Value.ToString() : null))
                .ForMember(d => d.HighestQualification, o => o.MapFrom(s => s.HighestQualification.HasValue ? s.HighestQualification.Value.ToString() : null))
                .ForMember(d => d.Province, o => o.MapFrom(s => ProvinceToDisplayString(s.Province)))

                // JSON -> Dictionary<string,string> (null-safe)
                .ForMember(d => d.EmergencyContact, o => o.MapFrom(s => ToDict(s.EmergencyContact)))

                // active cases list for PersonDto
                .ForMember(d => d.ActiveCases, o => o.MapFrom(s =>
                    s.Cases.Where(c => c.Status != CaseStatus.Closed).ToList()))

                // worker assignment
                .ForMember(d => d.AssignedWorkerId, o => o.MapFrom(s => s.AssignedWorkerId))
                .ForMember(d => d.AssignedWorkerName, o => o.MapFrom(s =>
                    s.AssignedWorker != null ? $"{s.AssignedWorker.FirstName} {s.AssignedWorker.LastName}" : null));

            CreateMap<Person, PersonSummaryDto>()
                .ForMember(d => d.FullName, o => o.MapFrom(s => $"{s.FirstName} {s.LastName}"))
                .ForMember(d => d.Title, o => o.MapFrom(s => s.Title))
                .ForMember(d => d.Race, o => o.MapFrom(s => s.Race.HasValue ? s.Race.Value.ToString() : null))
                .ForMember(d => d.HighestQualification, o => o.MapFrom(s => s.HighestQualification.HasValue ? s.HighestQualification.Value.ToString() : null))
                .ForMember(d => d.Province, o => o.MapFrom(s => ProvinceToDisplayString(s.Province)))
                .ForMember(d => d.ActiveCasesCount, o => o.MapFrom(s =>
                    s.Cases.Count(c => c.Status != CaseStatus.Closed)))
                // enums -> strings
                .ForMember(d => d.DisabilityTypes, o => o.MapFrom(s =>
                    s.DisabilityProfiles.Select(dp => dp.DisabilityType.ToString()).ToList()))
                .ForMember(d => d.LastUpdated, o => o.MapFrom(s => s.UpdatedAt))
                .ForMember(d => d.AssignedWorkerName, o => o.MapFrom(s =>
                    s.AssignedWorker != null ? $"{s.AssignedWorker.FirstName} {s.AssignedWorker.LastName}" : null));

            CreateMap<Person, PersonLookupDto>()
                .ForMember(d => d.FullName, o => o.MapFrom(s => $"{s.FirstName} {s.LastName}"))
                .ForMember(d => d.Title, o => o.MapFrom(s => s.Title))
                .ForMember(d => d.IdNumber, o => o.MapFrom(s => s.IdentityNumber))
                .ForMember(d => d.Race, o => o.MapFrom(s => s.Race.HasValue ? s.Race.Value.ToString() : null))
                .ForMember(d => d.Province, o => o.MapFrom(s => ProvinceToDisplayString(s.Province)));

            // ===== Create DTO -> Entity =====
            CreateMap<CreatePersonRequest, Person>()
                // renamed props (DTO -> Entity)
                .ForMember(d => d.IdentityNumber, o => o.MapFrom(s => s.IdNumber))
                .ForMember(d => d.PhoneNumber, o => o.MapFrom(s => s.Phone))

                // simple props (pass-through)
                .ForMember(d => d.Title, o => o.MapFrom(s => s.Title))

                // strings/numbers -> nullable enums
                .ForMember(d => d.Gender, o => o.MapFrom(s => ParseNullableEnum<Gender>(s.Gender)))
                .ForMember(d => d.Race, o => o.MapFrom(s => ParseNullableEnum<Race>(s.Race)))
                .ForMember(d => d.HighestQualification, o => o.MapFrom(s => ParseNullableEnum<Qualification>(s.HighestQualification)))
                .ForMember(d => d.Province, o => o.MapFrom(s => ParseProvince(s.Province)))

                // JSON conversion
                .ForMember(d => d.EmergencyContact, o => o.MapFrom(s => ToJson(s.EmergencyContact)))

                // consent timestamp convenience
                .ForMember(d => d.ConsentTimestamp, o => o.MapFrom(s => s.ConsentDataSharing ? DateTime.UtcNow : (DateTime?)null))

                // infra/nav
                .ForMember(d => d.Id, o => o.Ignore())
                .ForMember(d => d.CreatedAt, o => o.Ignore())
                .ForMember(d => d.UpdatedAt, o => o.Ignore())
                .ForMember(d => d.CreatedById, o => o.Ignore())
                .ForMember(d => d.UpdatedById, o => o.Ignore())
                .ForMember(d => d.IsActive, o => o.Ignore())
                .ForMember(d => d.IsDeleted, o => o.Ignore())
                .ForMember(d => d.PrimaryDisability, o => o.Ignore())
                .ForMember(d => d.EncryptedPersonalData, o => o.Ignore())
                .ForMember(d => d.Cases, o => o.Ignore())
                .ForMember(d => d.Assessments, o => o.Ignore())
                .ForMember(d => d.DataPermissions, o => o.Ignore())
                .ForMember(d => d.Consents, o => o.Ignore())
                .ForMember(d => d.DisabilityProfiles, o => o.Ignore())
                .ForMember(d => d.AssignedWorker, o => o.Ignore())
                .ForMember(d => d.CreatedBy, o => o.Ignore())
                .ForMember(d => d.UpdatedBy, o => o.Ignore())
                .ForAllMembers(o => o.Condition((src, dest, srcMember) => srcMember != null));

            // ===== Update DTO -> Entity =====
            CreateMap<UpdatePersonRequest, Person>()
                // renamed props
                .ForMember(d => d.PhoneNumber, o => o.MapFrom(s => s.Phone))

                // simple props
                .ForMember(d => d.Title, o => o.MapFrom(s => s.Title))

                // enums
                .ForMember(d => d.Gender, o => o.MapFrom(s => ParseNullableEnum<Gender>(s.Gender)))
                .ForMember(d => d.Race, o => o.MapFrom(s => ParseNullableEnum<Race>(s.Race)))
                .ForMember(d => d.HighestQualification, o => o.MapFrom(s => ParseNullableEnum<Qualification>(s.HighestQualification)))
                .ForMember(d => d.Province, o => o.MapFrom(s => ParseProvince(s.Province)))

                // JSON conversion
                .ForMember(d => d.EmergencyContact, o => o.MapFrom(s => ToJson(s.EmergencyContact)))

                // protect immutable/system fields
                .ForMember(d => d.Id, o => o.Ignore())
                .ForMember(d => d.CreatedAt, o => o.Ignore())
                .ForMember(d => d.UpdatedAt, o => o.Ignore())
                .ForMember(d => d.CreatedById, o => o.Ignore())
                .ForMember(d => d.UpdatedById, o => o.Ignore())
                .ForMember(d => d.IdentityNumber, o => o.Ignore())
                .ForMember(d => d.ConsentDataSharing, o => o.Ignore())
                .ForMember(d => d.ConsentTimestamp, o => o.Ignore())
                .ForMember(d => d.IsActive, o => o.Ignore())
                .ForMember(d => d.IsDeleted, o => o.Ignore())
                .ForMember(d => d.PrimaryDisability, o => o.Ignore())
                .ForMember(d => d.EncryptedPersonalData, o => o.Ignore())

                // navigation properties (handled manually or read-only)
                .ForMember(d => d.AssignedWorker, o => o.Ignore())
                .ForMember(d => d.CreatedBy, o => o.Ignore())
                .ForMember(d => d.UpdatedBy, o => o.Ignore())
                .ForMember(d => d.DisabilityProfiles, o => o.Ignore())
                .ForMember(d => d.Cases, o => o.Ignore())
                .ForMember(d => d.Assessments, o => o.Ignore())
                .ForMember(d => d.DataPermissions, o => o.Ignore())
                .ForMember(d => d.Consents, o => o.Ignore())
                .ForAllMembers(o => o.Condition((src, dest, srcMember) => srcMember != null));

            // ===== Disability Profile mappings =====
            CreateMap<DisabilityProfile, DisabilityProfileDto>()
                .ForMember(dest => dest.Severity, opt => opt.MapFrom(src => src.Severity.ToString()))
                .ForMember(dest => dest.FunctionalLimitations, opt => opt.MapFrom(src => FromJsonList(src.FunctionalLimitations)))
                .ForMember(dest => dest.AssistiveDevices, opt => opt.MapFrom(src => FromJsonList(src.AssistiveDevices)));

            CreateMap<CreateDisabilityProfileRequest, DisabilityProfile>()
                .ForMember(dest => dest.Severity, opt => opt.MapFrom(src =>
                    Enum.IsDefined(typeof(Severity), src.Severity)
                        ? (Severity)Enum.Parse(typeof(Severity), src.Severity, true)
                        : Severity.Mild))
                .ForMember(dest => dest.FunctionalLimitations, opt => opt.MapFrom(src => ToJsonList(src.FunctionalLimitations)))
                .ForMember(dest => dest.AssistiveDevices, opt => opt.MapFrom(src => ToJsonList(src.AssistiveDevices)))
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.PersonId, opt => opt.Ignore())
                .ForMember(dest => dest.Person, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore());
        }

        // ---------- helpers ----------

        /// <summary>
        /// Converts Province enum to its string name for the frontend.
        /// e.g. Province.KwaZuluNatal → "KwaZuluNatal"
        /// </summary>
        private static string? ProvinceToDisplayString(Province? province)
        {
            if (!province.HasValue) return null;
            return province.Value.ToString();
        }

        /// <summary>
        /// Parses a province display string (from Angular) back to the C# enum.
        /// Handles both display format ("Eastern Cape") and enum names ("EasternCape").
        /// </summary>
        private static Province? ParseProvince(string? value)
        {
            if (string.IsNullOrWhiteSpace(value)) return null;
            return value switch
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
                _ => ParseNullableEnum<Province>(value) // fallback for enum names
            };
        }

        private static TEnum? ParseNullableEnum<TEnum>(object value) where TEnum : struct
        {
            if (value == null) return null;

            // numeric?
            if (int.TryParse(value.ToString(), out var num) && Enum.IsDefined(typeof(TEnum), num))
                return (TEnum)(object)num;

            // name (case-insensitive)
            if (Enum.TryParse<TEnum>(value.ToString(), true, out var parsed))
                return parsed;

            return null; // unmappable -> null
        }

        private static List<string>? FromJsonList(string? json)
        {
            if (string.IsNullOrWhiteSpace(json)) return null;
            try
            {
                return JsonSerializer.Deserialize<List<string>>(json);
            }
            catch
            {
                return null;
            }
        }

        private static string? ToJsonList(List<string>? list)
        {
            if (list == null || list.Count == 0) return null;
            return JsonSerializer.Serialize(list);
        }

        private static string? ToJson(Dictionary<string, string>? dict)
        {
            if (dict == null) return null;
            return JsonSerializer.Serialize(dict);
        }

        private static Dictionary<string, string>? ToDict(string? json)
        {
            if (string.IsNullOrWhiteSpace(json)) return null;
            try
            {
                return JsonSerializer.Deserialize<Dictionary<string, string>>(json);
            }
            catch
            {
                return null; // tolerate bad/legacy JSON
            }
        }
    }
}