using HalaqaEduManager.Domain.Common;

namespace HalaqaEduManager.Domain.Entities;

public class CoCurriculum : ActiveSoftDeletableEntity
{
    public string Name { get; set; } = default!;
    public string? Description { get; set; }
    public ICollection<TeacherCoCurriculum> TeacherCoCurriculums { get; set; } = new List<TeacherCoCurriculum>();
    public ICollection<StudentCoCurriculum> StudentCoCurriculums { get; set; } = new List<StudentCoCurriculum>();
}