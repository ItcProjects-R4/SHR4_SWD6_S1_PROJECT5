using HalaqaEduManager.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HalaqaEduManager.Persistence.Configurations;

public class TeacherSupervisionConfiguration : IEntityTypeConfiguration<TeacherSupervision>
{
    public void Configure(EntityTypeBuilder<TeacherSupervision> builder)
    {
        builder.ToTable("TeacherSupervisions", table =>
        {
            table.HasCheckConstraint(
                "CK_TeacherSupervisions_DifferentTeachers",
                "[SupervisorTeacherId] <> [TeacherId]");

            table.HasCheckConstraint(
                "CK_TeacherSupervisions_GradeOfManagement",
                "[GradeOfManagement] >= 0 AND [GradeOfManagement] <= 100");

            table.HasCheckConstraint(
                "CK_TeacherSupervisions_GradeOfDiscipline",
                "[GradeOfDiscipline] >= 0 AND [GradeOfDiscipline] <= 100");

            table.HasCheckConstraint(
                "CK_TeacherSupervisions_GradeOfScientificAbility",
                "[GradeOfScientificAbility] >= 0 AND [GradeOfScientificAbility] <= 100");
        });

        builder.HasKey(x => x.Id);

        builder.Property(x => x.SupervisionDate)
            .IsRequired();

        builder.Property(x => x.GradeOfManagement)
            .HasPrecision(5, 2)
            .IsRequired();

        builder.Property(x => x.GradeOfDiscipline)
            .HasPrecision(5, 2)
            .IsRequired();

        builder.Property(x => x.GradeOfScientificAbility)
            .HasPrecision(5, 2)
            .IsRequired();

        builder.Property(x => x.Notes)
            .HasMaxLength(1000);

        builder.Property(x => x.CreatedAt)
            .IsRequired();

        builder.HasOne(x => x.SupervisorTeacher)
            .WithMany(x => x.SupervisionsGiven)
            .HasForeignKey(x => x.SupervisorTeacherId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Teacher)
            .WithMany(x => x.SupervisionsReceived)
            .HasForeignKey(x => x.TeacherId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}