using HalaqaEduManager.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HalaqaEduManager.Persistence.Configurations;

public class StudentCoCurriculumConfiguration : IEntityTypeConfiguration<StudentCoCurriculum>
{
    public void Configure(EntityTypeBuilder<StudentCoCurriculum> builder)
    {
        builder.ToTable("StudentCoCurriculums", table =>
        {
            table.HasCheckConstraint(
                "CK_StudentCoCurriculums_EndDate",
                "[EndDate] IS NULL OR [EndDate] >= [StartDate]");

            table.HasCheckConstraint(
                "CK_StudentCoCurriculums_Grade",
                "[Grade] IS NULL OR ([Grade] >= 0 AND [Grade] <= 100)");
        });

        builder.HasKey(x => x.Id);

        builder.Property(x => x.StartDate)
            .IsRequired();

        builder.Property(x => x.Status)
            .IsRequired();

        builder.Property(x => x.Grade)
            .HasPrecision(5, 2);

        builder.HasOne(x => x.Student)
            .WithMany(x => x.StudentCoCurriculums)
            .HasForeignKey(x => x.StudentId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.CoCurriculum)
            .WithMany(x => x.StudentCoCurriculums)
            .HasForeignKey(x => x.CoCurriculumId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new { x.StudentId, x.CoCurriculumId })
            .IsUnique();
    }
}