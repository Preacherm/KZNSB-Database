using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace DisabilityServices.Core.Entities
{
    public class CaseNoteComment : BaseEntity
    {
        [Required]
        public Guid CaseNoteId { get; set; }
        public virtual CaseNote CaseNote { get; set; } = null!;

        [Required]
        public Guid AuthorId { get; set; }
        public virtual ApplicationUser Author { get; set; } = null!;

        [Required]
        public string Content { get; set; } = string.Empty;

        public Guid? ParentCommentId { get; set; }
        public virtual CaseNoteComment? ParentComment { get; set; }

        public virtual ICollection<CaseNoteComment> Replies { get; set; } = new List<CaseNoteComment>();

        public bool IsEdited { get; set; }
        public DateTime? EditedDate { get; set; }

        [MaxLength(500)]
        public string? EditReason { get; set; }
    }
}