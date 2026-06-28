using HalaqaEduManager.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HalaqaEduManager.Persistence.Configurations;

public class PreparationConfiguration : IEntityTypeConfiguration<Preparation>
{
    public void Configure(EntityTypeBuilder<Preparation> builder)
    {
        builder.ToTable("Preparations", table =>
        {
            table.HasCheckConstraint(
                "CK_Preparations_AyahRange",
                "[StartingAyah] > 0 AND [EndingAyah] >= [StartingAyah]");
        });

        builder.HasKey(x => x.Id);

        builder.Property(x => x.PreparationDate)
            .IsRequired();

        builder.Property(x => x.Type)
            .IsRequired();

        builder.Property(x => x.Status)
            .IsRequired();

        builder.Property(x => x.StartingAyah)
            .IsRequired();

        builder.Property(x => x.EndingAyah)
            .IsRequired();

        builder.Property(x => x.Notes)
            .HasMaxLength(1000);

        builder.Property(x => x.CreatedAt)
            .IsRequired();

        builder.HasOne(x => x.Student)
            .WithMany(x => x.Preparations)
            .HasForeignKey(x => x.StudentId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Teacher)
            .WithMany(x => x.Preparations)
            .HasForeignKey(x => x.TeacherId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasOne(x => x.Surah)
            .WithMany(x => x.Preparations)
            .HasForeignKey(x => x.SurahId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Halaqa)
            .WithMany(x => x.Preparations)
            .HasForeignKey(x => x.HalaqaId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasIndex(x => new { x.StudentId, x.PreparationDate });

        builder.HasIndex(x => new { x.SurahId, x.StartingAyah, x.EndingAyah });
    }
}