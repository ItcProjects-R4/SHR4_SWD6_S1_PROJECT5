using HalaqaEduManager.Domain.Common;
using HalaqaEduManager.Domain.Enums;

namespace HalaqaEduManager.Domain.Entities;

public class StudentAchievement : AuditableEntity
{
    public Guid StudentId { get; set; }
    public Student Student { get; set; } = default!;

    public AchievementType AchievementType { get; set; }
    public string Description { get; set; } = default!;
    public DateOnly DateAwarded { get; set; }
    public string? Notes { get; set; }
}