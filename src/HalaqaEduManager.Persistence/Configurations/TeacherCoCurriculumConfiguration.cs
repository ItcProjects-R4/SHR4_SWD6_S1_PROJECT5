using HalaqaEduManager.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HalaqaEduManager.Persistence.Configurations;

public class TeacherCoCurriculumConfiguration : IEntityTypeConfiguration<TeacherCoCurriculum>
{
    public void Configure(EntityTypeBuilder<TeacherCoCurriculum> builder)
    {
        builder.ToTable("TeacherCoCurriculums", table =>
        {
            table.HasCheckConstraint(
                "CK_TeacherCoCurriculums_EndDate",
                "[EndDate] IS NULL OR [StartDate] IS NULL OR [EndDate] >= [StartDate]");
        });

        builder.HasKey(x => x.Id);

        builder.Property(x => x.IsActive)
            .IsRequired();

        builder.HasOne(x => x.Teacher)
            .WithMany(x => x.TeacherCoCurriculums)
            .HasForeignKey(x => x.TeacherId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.CoCurriculum)
            .WithMany(x => x.TeacherCoCurriculums)
            .HasForeignKey(x => x.CoCurriculumId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new { x.TeacherId, x.CoCurriculumId })
            .IsUnique();
    }
}