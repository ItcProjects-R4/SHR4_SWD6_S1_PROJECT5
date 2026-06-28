using HalaqaEduManager.Domain.Common;
using HalaqaEduManager.Domain.Enums;

namespace HalaqaEduManager.Domain.Entities;

public class StudentActivityParticipation : BaseEntity
{
    public Guid StudentId { get; set; }
    public Student Student { get; set; } = default!;

    public Guid StudentActivityId { get; set; }
    public StudentActivity StudentActivity { get; set; } = default!;

    public ActivityParticipationStatus ParticipationStatus { get; set; }

    public string? Notes { get; set; }
}