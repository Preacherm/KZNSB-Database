using DisabilityServices.Core.Enums;
using System.ComponentModel.DataAnnotations;

namespace DisabilityServices.Core.Entities
{
    public class CaseParticipant : BaseEntity
    {
        public Guid CaseId { get; set; }
        public virtual Case Case { get; set; } = null!;

        public Guid UserId { get; set; }
        public virtual ApplicationUser User { get; set; } = null!;

        public CaseParticipantRole Role { get; set; } = CaseParticipantRole.Collaborator;

        [MaxLength(500)]
        public string? Notes { get; set; }

        public DateTime JoinedAt { get; set; } = DateTime.UtcNow;
        public DateTime? LeftAt { get; set; }
    }
}
