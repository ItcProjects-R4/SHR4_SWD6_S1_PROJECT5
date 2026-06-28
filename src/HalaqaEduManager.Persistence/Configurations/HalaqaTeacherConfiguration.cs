using HalaqaEduManager.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HalaqaEduManager.Persistence.Configurations;

public class HalaqaTeacherConfiguration : IEntityTypeConfiguration<HalaqaTeacher>
{
    public void Configure(EntityTypeBuilder<HalaqaTeacher> builder)
    {
        builder.ToTable("HalaqaTeachers", table =>
        {
            table.HasCheckConstraint(
                "CK_HalaqaTeachers_EndDate",
                "[EndDate] IS NULL OR [EndDate] >= [StartDate]");
        });

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Role)
            .IsRequired();

        builder.Property(x => x.StartDate)
            .IsRequired();

        builder.Property(x => x.IsActive)
            .IsRequired();

        builder.HasOne(x => x.Halaqa)
            .WithMany(x => x.HalaqaTeachers)
            .HasForeignKey(x => x.HalaqaId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Teacher)
            .WithMany(x => x.HalaqaTeachers)
            .HasForeignKey(x => x.TeacherId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new { x.HalaqaId, x.TeacherId, x.StartDate })
            .IsUnique();
    }
}