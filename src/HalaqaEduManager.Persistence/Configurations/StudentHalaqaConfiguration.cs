using HalaqaEduManager.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HalaqaEduManager.Persistence.Configurations;

public class StudentHalaqaConfiguration : IEntityTypeConfiguration<StudentHalaqa>
{
    public void Configure(EntityTypeBuilder<StudentHalaqa> builder)
    {
        builder.ToTable("StudentHalaqas", table =>
        {
            table.HasCheckConstraint(
                "CK_StudentHalaqas_LeaveDate",
                "[LeaveDate] IS NULL OR [LeaveDate] >= [JoinDate]");
        });

        builder.HasKey(x => x.Id);

        builder.Property(x => x.JoinDate)
            .IsRequired();

        builder.Property(x => x.IsCurrent)
            .IsRequired();

        builder.HasOne(x => x.Student)
            .WithMany(x => x.StudentHalaqas)
            .HasForeignKey(x => x.StudentId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Halaqa)
            .WithMany(x => x.StudentHalaqas)
            .HasForeignKey(x => x.HalaqaId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new { x.StudentId, x.HalaqaId, x.JoinDate })
            .IsUnique();

        builder.HasIndex(x => new { x.StudentId, x.IsCurrent })
            .IsUnique()
            .HasFilter("[IsCurrent] = 1");
    }
}