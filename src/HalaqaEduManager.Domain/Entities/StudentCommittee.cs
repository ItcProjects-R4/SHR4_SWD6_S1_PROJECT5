using HalaqaEduManager.Domain.Common;

namespace HalaqaEduManager.Domain.Entities;

public class StudentCommittee : ActiveSoftDeletableEntity
{
    public string Name { get; set; } = default!;
    public string? Description { get; set; }
    public ICollection<StudentCommitteeMembership> Memberships { get; set; } = new List<StudentCommitteeMembership>();
    public ICollection<StudentCommitteeManager> Managers { get; set; } = new List<StudentCommitteeManager>();
    public ICollection<StudentActivityOrganization> ActivityOrganizations { get; set; } = new List<StudentActivityOrganization>();
}