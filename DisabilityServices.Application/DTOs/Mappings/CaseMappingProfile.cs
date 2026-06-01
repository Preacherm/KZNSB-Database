using AutoMapper;
using DisabilityServices.Application.DTOs.Request;
using DisabilityServices.Core.Entities;
using DisabilityServices.Core.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DisabilityServices.Application.DTOs.Mappings
{
    public class CaseMappingProfile : Profile
    {
        public CaseMappingProfile()
        {
            // All Case-related mappings are consolidated in CompleteMappingProfile.cs
            // to avoid duplicate AutoMapper registrations.
        }
    }
}
