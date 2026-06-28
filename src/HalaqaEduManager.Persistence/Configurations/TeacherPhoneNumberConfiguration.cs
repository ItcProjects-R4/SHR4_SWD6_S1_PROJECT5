using HalaqaEduManager.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HalaqaEduManager.Persistence.Configurations;

public class TeacherPhoneNumberConfiguration : IEntityTypeConfiguration<TeacherPhoneNumber>
{
    public void Configure(EntityTypeBuilder<TeacherPhoneNumber> builder)
    {
        builder.ToTable("TeacherPhoneNumbers");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.PhoneNumber)
            .IsRequired()
            .HasMaxLength(30);

        builder.Property(x => x.IsPrimary)
            .IsRequired();

        builder.HasOne(x => x.Teacher)
            .WithMany(x => x.PhoneNumbers)
            .HasForeignKey(x => x.TeacherId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(x => new { x.TeacherId, x.PhoneNumber })
            .IsUnique();

        builder.HasIndex(x => new { x.TeacherId, x.IsPrimary })
            .IsUnique()
            .HasFilter("[IsPrimary] = 1");
    }
}