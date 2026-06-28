using HalaqaEduManager.Domain.Common;

namespace HalaqaEduManager.Domain.Entities;

public class StudentActivity : SoftDeletableEntity
{
    public string Name { get; set; } = default!;
    public string Description { get; set; } = default!;

    public DateTime ActivityDate { get; set; }

    public string? Location { get; set; }

    public ICollection<StudentActivityParticipation> Participations { get; set; } = new List<StudentActivityParticipation>();
    public ICollection<StudentActivityOrganization> Organizations { get; set; } = new List<StudentActivityOrganization>();
}