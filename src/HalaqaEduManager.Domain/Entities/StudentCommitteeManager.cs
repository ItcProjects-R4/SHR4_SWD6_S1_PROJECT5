using HalaqaEduManager.Domain.Common;

namespace HalaqaEduManager.Domain.Entities;

public class StudentCommitteeManager : BaseEntity
{
    public Guid StudentId { get; set; }
    public Student Student { get; set; } = default!;

    public Guid StudentCommitteeId { get; set; }
    public StudentCommittee StudentCommittee { get; set; } = default!;

    public DateOnly StartDate { get; set; }
    public DateOnly? EndDate { get; set; }

    public bool IsCurrent { get; set; }
}
