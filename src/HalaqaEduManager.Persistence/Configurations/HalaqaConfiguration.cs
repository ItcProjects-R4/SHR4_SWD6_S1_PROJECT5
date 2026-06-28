using HalaqaEduManager.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HalaqaEduManager.Persistence.Configurations;

public class HalaqaConfiguration : IEntityTypeConfiguration<Halaqa>
{
    public void Configure(EntityTypeBuilder<Halaqa> builder)
    {
        builder.ToTable("Halaqas", table =>
        {
            table.HasCheckConstraint(
                "CK_Halaqas_Capacity",
                "[Capacity] IS NULL OR [Capacity] > 0");
        });

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(150);

        builder.HasIndex(x => x.Name)
            .IsUnique();

        builder.Property(x => x.Description)
            .HasMaxLength(1000);

        builder.Property(x => x.GenderType)
            .IsRequired();

        builder.Property(x => x.IsActive)
            .IsRequired();

        builder.Property(x => x.IsDeleted)
            .IsRequired();

        builder.Property(x => x.CreatedAt)
            .IsRequired();

        // Configure relationships with cascade delete behavior
        builder.HasMany(x => x.StudentHalaqas)
            .WithOne(x => x.Halaqa)
            .HasForeignKey(x => x.HalaqaId)
            .OnDelete(DeleteBehavior.Restrict); // Prevent deletion if students are enrolled

        builder.HasMany(x => x.HalaqaTeachers)
            .WithOne(x => x.Halaqa)
            .HasForeignKey(x => x.HalaqaId)
            .OnDelete(DeleteBehavior.Cascade); // Delete teacher assignments when halaqa is deleted

        builder.HasMany(x => x.Recitations)
            .WithOne(x => x.Halaqa)
            .HasForeignKey(x => x.HalaqaId)
            .OnDelete(DeleteBehavior.SetNull); // Keep recitations but remove halaqa reference

        builder.HasMany(x => x.Attendances)
            .WithOne(x => x.Halaqa)
            .HasForeignKey(x => x.HalaqaId)
            .OnDelete(DeleteBehavior.Restrict); // Prevent deletion if attendance records exist
    }
}