using HalaqaEduManager.Domain.Common;
using HalaqaEduManager.Domain.Enums;

namespace HalaqaEduManager.Domain.Entities;

public class StudentGuardian : BaseEntity
{
    public Guid StudentId { get; set; }
    public Student Student { get; set; } = default!;

    public Guid GuardianId { get; set; }
    public Guardian Guardian { get; set; } = default!;

    public RelationshipType RelationshipType { get; set; }
    public bool IsPrimary { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}