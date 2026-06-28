using HalaqaEduManager.Domain.Common;

namespace HalaqaEduManager.Domain.Entities;

public class TeacherSupervision : AuditableEntity
{
    public Guid SupervisorTeacherId { get; set; }
    public Teacher SupervisorTeacher { get; set; } = default!;

    public Guid TeacherId { get; set; }
    public Teacher Teacher { get; set; } = default!;

    public DateOnly SupervisionDate { get; set; }

    public decimal GradeOfManagement { get; set; }
    public decimal GradeOfDiscipline { get; set; }
    public decimal GradeOfScientificAbility { get; set; }

    public string? Notes { get; set; }

}