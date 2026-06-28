using HalaqaEduManager.Domain.Common;
using HalaqaEduManager.Domain.Enums;

namespace HalaqaEduManager.Domain.Entities;

public class Attendance : BaseEntity
{
    public Guid StudentId { get; set; }
    public Student Student { get; set; } = default!;

    public Guid HalaqaId { get; set; }
    public Halaqa Halaqa { get; set; } = default!;

    public DateOnly AttendanceDate { get; set; }

    public AttendanceStatus Status { get; set; }

    public Guid? RecordedByTeacherId { get; set; }
    public Teacher? RecordedByTeacher { get; set; }

    public string? Notes { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
