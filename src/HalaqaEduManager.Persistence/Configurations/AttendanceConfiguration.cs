using HalaqaEduManager.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HalaqaEduManager.Persistence.Configurations;

public class AttendanceConfiguration : IEntityTypeConfiguration<Attendance>
{
    public void Configure(EntityTypeBuilder<Attendance> builder)
    {
        builder.ToTable("Attendances");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.AttendanceDate)
            .IsRequired();

        builder.Property(x => x.Status)
            .IsRequired();

        builder.Property(x => x.Notes)
            .HasMaxLength(1000);

        builder.Property(x => x.CreatedAt)
            .IsRequired();

        builder.HasOne(x => x.Student)
            .WithMany(x => x.Attendances)
            .HasForeignKey(x => x.StudentId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Halaqa)
            .WithMany(x => x.Attendances)
            .HasForeignKey(x => x.HalaqaId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.RecordedByTeacher)
            .WithMany(x => x.RecordedAttendances)
            .HasForeignKey(x => x.RecordedByTeacherId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasIndex(x => new { x.StudentId, x.HalaqaId, x.AttendanceDate })
            .IsUnique();
    }
}