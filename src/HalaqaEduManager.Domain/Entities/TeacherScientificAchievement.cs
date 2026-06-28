using HalaqaEduManager.Domain.Common;

namespace HalaqaEduManager.Domain.Entities;

public class TeacherScientificAchievement : AuditableEntity
{
    public Guid TeacherId { get; set; }
    public Teacher Teacher { get; set; } = default!;

    public string Title { get; set; } = default!;
    public string? Description { get; set; }
    public DateOnly? AchievementDate { get; set; }

}