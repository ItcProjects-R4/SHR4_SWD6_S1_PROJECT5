using HalaqaEduManager.Domain.Common;
using HalaqaEduManager.Domain.Enums;

namespace HalaqaEduManager.Domain.Entities;

public class Halaqa : ActiveSoftDeletableEntity
{
    public string Name { get; set; } = default!;
    public string? Description { get; set; }

    public GenderType GenderType { get; set; }
    public int? Capacity { get; set; }

    public ICollection<StudentHalaqa> StudentHalaqas { get; set; } = new List<StudentHalaqa>();
    public ICollection<HalaqaTeacher> HalaqaTeachers { get; set; } = new List<HalaqaTeacher>();

    public ICollection<Recitation> Recitations { get; set; } = new List<Recitation>();
    public ICollection<Preparation> Preparations { get; set; } = new List<Preparation>();
    public ICollection<Attendance> Attendances { get; set; } = new List<Attendance>();
}