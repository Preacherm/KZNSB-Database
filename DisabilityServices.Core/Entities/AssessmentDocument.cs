using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DisabilityServices.Core.Entities
{
    public class AssessmentDocument : BaseEntity
    {
        [Required]
        public Guid AssessmentId { get; set; }
        public virtual Assessment Assessment { get; set; } = null!;

        [Required]
        [MaxLength(200)]
        public string DocumentName { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string DocumentType { get; set; } = string.Empty;

        [MaxLength(500)]
        public string Description { get; set; } = string.Empty;

        [Required]
        [MaxLength(500)]
        public string FilePath { get; set; } = string.Empty;

        public long FileSizeBytes { get; set; }

        [Required]
        [MaxLength(100)]
        public string ContentType { get; set; } = string.Empty;

        public bool IsRequired { get; set; }
        public bool IsUploaded { get; set; }
        public DateTime? UploadedDate { get; set; }
    }
}
