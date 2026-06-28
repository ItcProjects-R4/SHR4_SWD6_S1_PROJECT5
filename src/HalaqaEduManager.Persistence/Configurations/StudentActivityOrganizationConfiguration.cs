using HalaqaEduManager.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HalaqaEduManager.Persistence.Configurations;

public class StudentActivityOrganizationConfiguration : IEntityTypeConfiguration<StudentActivityOrganization>
{
    public void Configure(EntityTypeBuilder<StudentActivityOrganization> builder)
    {
        builder.ToTable("StudentActivityOrganizations");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Role)
            .HasMaxLength(100);

        builder.Property(x => x.Notes)
            .HasMaxLength(1000);

        builder.HasOne(x => x.StudentCommittee)
            .WithMany(x => x.ActivityOrganizations)
            .HasForeignKey(x => x.StudentCommitteeId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.StudentActivity)
            .WithMany(x => x.Organizations)
            .HasForeignKey(x => x.StudentActivityId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new { x.StudentCommitteeId, x.StudentActivityId })
            .IsUnique();
    }
}