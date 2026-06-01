using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using DisabilityServices.Core.Entities;

namespace DisabilityServices.Infrastructure.Data.Configurations
{
    public class CaseNoteCommentConfiguration : IEntityTypeConfiguration<CaseNoteComment>
    {
        public void Configure(EntityTypeBuilder<CaseNoteComment> builder)
        {
            builder.ToTable("CaseNoteComments");

            // Primary key
            builder.HasKey(c => c.Id);

            // Properties
            builder.Property(c => c.Content)
                .IsRequired()
                .HasMaxLength(2000); // Adjust as needed

            builder.Property(c => c.EditReason)
                .HasMaxLength(500);

            // Relationships

            // Relationship to CaseNote
            builder.HasOne(c => c.CaseNote)
                .WithMany(cn => cn.Comments)
                .HasForeignKey(c => c.CaseNoteId)
                .OnDelete(DeleteBehavior.Cascade);

            // Relationship to Author (ApplicationUser)
            builder.HasOne(c => c.Author)
                .WithMany() // ApplicationUser doesn't need a navigation back to comments
                .HasForeignKey(c => c.AuthorId)
                .OnDelete(DeleteBehavior.Restrict); // Don't delete comments if user is deleted

            // Self-referencing relationship for parent/child comments (threaded comments)
            builder.HasOne(c => c.ParentComment)
                .WithMany(c => c.Replies)
                .HasForeignKey(c => c.ParentCommentId)
                .OnDelete(DeleteBehavior.Restrict); // Don't cascade delete replies when parent is deleted

            // Indexes for better performance
            builder.HasIndex(c => c.CaseNoteId);
            builder.HasIndex(c => c.AuthorId);
            builder.HasIndex(c => c.ParentCommentId);
            builder.HasIndex(c => new { c.CaseNoteId, c.CreatedAt });
        }
    }
}