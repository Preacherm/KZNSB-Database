using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DisabilityServices.Core.Entities
{
    public class AssessmentScore : BaseEntity
    {
        [Required]
        public Guid AssessmentId { get; set; }
        public virtual Assessment Assessment { get; set; } = null!;

        [Required]
        [MaxLength(100)]
        public string Category { get; set; } = string.Empty;

        [Required]
        [MaxLength(200)]
        public string Subcategory { get; set; } = string.Empty;

        [Required]
        public decimal Score { get; set; }

        public decimal? MaxScore { get; set; }

        [MaxLength(500)]
        public string Comments { get; set; } = string.Empty;

        public int DisplayOrder { get; set; }
    }
}
