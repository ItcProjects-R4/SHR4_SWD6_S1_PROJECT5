using HalaqaEduManager.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HalaqaEduManager.Persistence.Configurations;

public class TeacherScientificAchievementConfiguration : IEntityTypeConfiguration<TeacherScientificAchievement>
{
    public void Configure(EntityTypeBuilder<TeacherScientificAchievement> builder)
    {
        builder.ToTable("TeacherScientificAchievements");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Title)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(x => x.Description)
            .HasMaxLength(1000);

        builder.Property(x => x.CreatedAt)
            .IsRequired();

        builder.HasOne(x => x.Teacher)
            .WithMany(x => x.ScientificAchievements)
            .HasForeignKey(x => x.TeacherId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}