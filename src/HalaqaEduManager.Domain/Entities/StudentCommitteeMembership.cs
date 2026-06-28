using HalaqaEduManager.Domain.Common;

namespace HalaqaEduManager.Domain.Entities;

public class StudentCommitteeMembership : BaseEntity
{
    public Guid StudentId { get; set; }
    public Student Student { get; set; } = default!;

    public Guid StudentCommitteeId { get; set; }
    public StudentCommittee StudentCommittee { get; set; } = default!;

    public DateOnly JoinDate { get; set; }
    public DateOnly? LeaveDate { get; set; }

    public bool IsCurrent { get; set; }
}