using HalaqaEduManager.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HalaqaEduManager.Persistence.Configurations;

public class StudentActivityParticipationConfiguration : IEntityTypeConfiguration<StudentActivityParticipation>
{
    public void Configure(EntityTypeBuilder<StudentActivityParticipation> builder)
    {
        builder.ToTable("StudentActivityParticipations");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.ParticipationStatus)
            .IsRequired();

        builder.Property(x => x.Notes)
            .HasMaxLength(1000);

        builder.HasOne(x => x.Student)
            .WithMany(x => x.ActivityParticipations)
            .HasForeignKey(x => x.StudentId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.StudentActivity)
            .WithMany(x => x.Participations)
            .HasForeignKey(x => x.StudentActivityId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new { x.StudentId, x.StudentActivityId })
            .IsUnique();
    }
}