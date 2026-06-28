using HalaqaEduManager.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HalaqaEduManager.Persistence.Configurations;

public class SurahConfiguration : IEntityTypeConfiguration<Surah>
{
    public void Configure(EntityTypeBuilder<Surah> builder)
    {
        builder.ToTable("Surahs", table =>
        {
            table.HasCheckConstraint(
                "CK_Surahs_Number",
                "[Number] >= 1 AND [Number] <= 114");

            table.HasCheckConstraint(
                "CK_Surahs_AyahCount",
                "[AyahCount] > 0");
        });

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Number)
            .IsRequired();

        builder.Property(x => x.NameArabic)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(x => x.NameEnglish)
            .HasMaxLength(100);

        builder.Property(x => x.AyahCount)
            .IsRequired();

        builder.Property(x => x.RevelationType)
            .IsRequired();

        builder.HasIndex(x => x.Number)
            .IsUnique();

        builder.HasIndex(x => x.NameArabic)
            .IsUnique();
    }
}