using DisabilityServices.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DisabilityServices.Application.Interfaces
{
    public interface IAssessmentTemplateService
    {
        Task<List<AssessmentTemplateDto>> GetAllTemplatesAsync();
        Task<AssessmentTemplateDto?> GetTemplateByIdAsync(Guid id);
        Task<AssessmentTemplateDto> CreateTemplateAsync(CreateAssessmentTemplateDto createDto, Guid userId);
        Task<AssessmentTemplateDto> UpdateTemplateAsync(Guid id, CreateAssessmentTemplateDto updateDto, Guid userId);
        Task<bool> DeleteTemplateAsync(Guid id, Guid userId);
        Task<List<AssessmentTemplateDto>> GetTemplatesByTypeAsync(Core.Enums.AssessmentType assessmentType);
    }
}
