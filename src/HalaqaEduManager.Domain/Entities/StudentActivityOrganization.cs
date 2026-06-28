using HalaqaEduManager.Domain.Common;

namespace HalaqaEduManager.Domain.Entities;

public class StudentActivityOrganization : BaseEntity
{
    public Guid StudentCommitteeId { get; set; }
    public StudentCommittee StudentCommittee { get; set; } = default!;

    public Guid StudentActivityId { get; set; }
    public StudentActivity StudentActivity { get; set; } = default!;

    public string? Role { get; set; }
    public string? Notes { get; set; }
}