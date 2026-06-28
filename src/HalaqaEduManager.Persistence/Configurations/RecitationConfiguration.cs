using HalaqaEduManager.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HalaqaEduManager.Persistence.Configurations;

public class RecitationConfiguration : IEntityTypeConfiguration<Recitation>
{
    public void Configure(EntityTypeBuilder<Recitation> builder)
    {
        builder.ToTable("Recitations", table =>
        {
            table.HasCheckConstraint(
                "CK_Recitations_AyahRange",
                "[StartingAyah] > 0 AND [EndingAyah] >= [StartingAyah]");

            table.HasCheckConstraint(
                "CK_Recitations_Grade",
                "[Grade] >= 0 AND [Grade] <= 100");
        });

        builder.HasKey(x => x.Id);

        builder.Property(x => x.RecitationDate)
            .IsRequired();

        builder.Property(x => x.Type)
            .IsRequired();

        builder.Property(x => x.StartingAyah)
            .IsRequired();

        builder.Property(x => x.EndingAyah)
            .IsRequired();

        builder.Property(x => x.EndingSurahId)
            .IsRequired();

        builder.Property(x => x.Grade)
            .HasPrecision(5, 2)
            .IsRequired();

        builder.Property(x => x.Notes)
            .HasMaxLength(1000);

        builder.Property(x => x.CreatedAt)
            .IsRequired();

        builder.HasOne(x => x.Student)
            .WithMany(x => x.Recitations)
            .HasForeignKey(x => x.StudentId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Teacher)
            .WithMany(x => x.Recitations)
            .HasForeignKey(x => x.TeacherId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Surah)
            .WithMany(x => x.Recitations)
            .HasForeignKey(x => x.SurahId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.EndingSurah)
            .WithMany()
            .HasForeignKey(x => x.EndingSurahId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Halaqa)
            .WithMany(x => x.Recitations)
            .HasForeignKey(x => x.HalaqaId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasIndex(x => new { x.StudentId, x.RecitationDate });

        builder.HasIndex(x => new { x.TeacherId, x.RecitationDate });

        builder.HasIndex(x => new { x.SurahId, x.EndingSurahId, x.StartingAyah, x.EndingAyah });
    }
}