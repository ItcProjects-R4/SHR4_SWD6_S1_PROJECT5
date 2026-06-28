using HalaqaEduManager.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HalaqaEduManager.Persistence.Configurations;

public class StudentCommitteeMembershipConfiguration : IEntityTypeConfiguration<StudentCommitteeMembership>
{
    public void Configure(EntityTypeBuilder<StudentCommitteeMembership> builder)
    {
        builder.ToTable("StudentCommitteeMemberships", table =>
        {
            table.HasCheckConstraint(
                "CK_StudentCommitteeMemberships_LeaveDate",
                "[LeaveDate] IS NULL OR [LeaveDate] >= [JoinDate]");
        });

        builder.HasKey(x => x.Id);

        builder.Property(x => x.JoinDate)
            .IsRequired();

        builder.Property(x => x.IsCurrent)
            .IsRequired();

        builder.HasOne(x => x.Student)
            .WithMany(x => x.CommitteeMemberships)
            .HasForeignKey(x => x.StudentId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.StudentCommittee)
            .WithMany(x => x.Memberships)
            .HasForeignKey(x => x.StudentCommitteeId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new { x.StudentId, x.StudentCommitteeId, x.JoinDate })
            .IsUnique();

        builder.HasIndex(x => new { x.StudentId, x.StudentCommitteeId, x.IsCurrent })
            .IsUnique()
            .HasFilter("[IsCurrent] = 1");
    }
}