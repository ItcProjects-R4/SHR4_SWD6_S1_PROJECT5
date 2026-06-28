using HalaqaEduManager.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HalaqaEduManager.Persistence.Configurations;

public class StudentActivityConfiguration : IEntityTypeConfiguration<StudentActivity>
{
    public void Configure(EntityTypeBuilder<StudentActivity> builder)
    {
        builder.ToTable("StudentActivities");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(x => x.Description)
            .IsRequired()
            .HasMaxLength(1000);

        builder.Property(x => x.ActivityDate)
            .IsRequired();

        builder.Property(x => x.Location)
            .HasMaxLength(250);

        builder.Property(x => x.IsDeleted)
            .IsRequired();

        builder.Property(x => x.CreatedAt)
            .IsRequired();
    }
}