using HalaqaEduManager.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HalaqaEduManager.Persistence.Configurations;

public class GuardianPhoneNumberConfiguration : IEntityTypeConfiguration<GuardianPhoneNumber>
{
    public void Configure(EntityTypeBuilder<GuardianPhoneNumber> builder)
    {
        builder.ToTable("GuardianPhoneNumbers");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.PhoneNumber)
            .IsRequired()
            .HasMaxLength(30);

        builder.Property(x => x.IsPrimary)
            .IsRequired();

        builder.HasOne(x => x.Guardian)
            .WithMany(x => x.PhoneNumbers)
            .HasForeignKey(x => x.GuardianId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(x => new { x.GuardianId, x.PhoneNumber })
            .IsUnique();

        builder.HasIndex(x => new { x.GuardianId, x.IsPrimary })
            .IsUnique()
            .HasFilter("[IsPrimary] = 1");
    }
}