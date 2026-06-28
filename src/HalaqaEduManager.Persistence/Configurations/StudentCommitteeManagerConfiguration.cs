using HalaqaEduManager.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HalaqaEduManager.Persistence.Configurations;

public class StudentCommitteeManagerConfiguration : IEntityTypeConfiguration<StudentCommitteeManager>
{
    public void Configure(EntityTypeBuilder<StudentCommitteeManager> builder)
    {
        builder.ToTable("StudentCommitteeManagers", table =>
        {
            table.HasCheckConstraint(
                "CK_StudentCommitteeManagers_EndDate",
                "[EndDate] IS NULL OR [EndDate] >= [StartDate]");
        });

        builder.HasKey(x => x.Id);

        builder.Property(x => x.StartDate)
            .IsRequired();

        builder.Property(x => x.IsCurrent)
            .IsRequired();

        builder.HasOne(x => x.Student)
            .WithMany(x => x.ManagedCommittees)
            .HasForeignKey(x => x.StudentId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.StudentCommittee)
            .WithMany(x => x.Managers)
            .HasForeignKey(x => x.StudentCommitteeId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new { x.StudentCommitteeId, x.IsCurrent })
            .IsUnique()
            .HasFilter("[IsCurrent] = 1");

        builder.HasIndex(x => new { x.StudentId, x.StudentCommitteeId, x.StartDate })
            .IsUnique();
    }
}