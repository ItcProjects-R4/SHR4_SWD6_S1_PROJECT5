using HalaqaEduManager.Domain.Common;
using HalaqaEduManager.Domain.Enums;

namespace HalaqaEduManager.Domain.Entities;

public class StudentCoCurriculum : BaseEntity
{
    public Guid StudentId { get; set; }
    public Student Student { get; set; } = default!;

    public Guid CoCurriculumId { get; set; }
    public CoCurriculum CoCurriculum { get; set; } = default!;

    public DateOnly StartDate { get; set; }
    public DateOnly? EndDate { get; set; }

    public CoCurriculumStatus Status { get; set; }

    public decimal? Grade { get; set; }
}