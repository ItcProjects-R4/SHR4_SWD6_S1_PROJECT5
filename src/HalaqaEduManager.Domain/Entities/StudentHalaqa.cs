using HalaqaEduManager.Domain.Common;

namespace HalaqaEduManager.Domain.Entities;

public class StudentHalaqa : BaseEntity
{
    public Guid StudentId { get; set; }
    public Student Student { get; set; } = default!;

    public Guid HalaqaId { get; set; }
    public Halaqa Halaqa { get; set; } = default!;

    public DateOnly JoinDate { get; set; }
    public DateOnly? LeaveDate { get; set; }

    public bool IsCurrent { get; set; }
}