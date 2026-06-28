using System;
using HalaqaEduManager.Domain.Enums;

namespace HalaqaEduManager.Application.DTOs;

public class StudentAchievementDto
{
    public Guid Id { get; set; }
    public Guid StudentId { get; set; }
    public string StudentName { get; set; } = default!;
    public AchievementType AchievementType { get; set; }
    public string Description { get; set; } = default!;
    public DateOnly DateAwarded { get; set; }
    public string? Notes { get; set; }
    public DateTime CreatedAt { get; set; }
}
