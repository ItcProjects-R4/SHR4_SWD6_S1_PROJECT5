using HalaqaEduManager.Domain.Common;

namespace HalaqaEduManager.Domain.Entities;

public class TeacherCoCurriculum : BaseEntity
{
    public Guid TeacherId { get; set; }
    public Teacher Teacher { get; set; } = default!;

    public Guid CoCurriculumId { get; set; }
    public CoCurriculum CoCurriculum { get; set; } = default!;

    public DateOnly? StartDate { get; set; }
    public DateOnly? EndDate { get; set; }

    public bool IsActive { get; set; } = true;
}