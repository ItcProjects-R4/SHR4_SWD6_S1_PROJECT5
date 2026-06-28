using HalaqaEduManager.Domain.Common;
using HalaqaEduManager.Domain.Enums;

namespace HalaqaEduManager.Domain.Entities;

public class Student : ActiveSoftDeletableEntity
{
    public Guid? UserId { get; set; }
    public ApplicationUser? User { get; set; }

    public string FirstName { get; set; } = default!;
    public string LastName { get; set; } = default!;
    public DateOnly DateOfBirth { get; set; }

    public Gender Gender { get; set; }
    public int Level { get; set; }

    public DateOnly EnrollmentDate { get; set; }    

    public ICollection<StudentAchievement> Achievements { get; set; } = new List<StudentAchievement>();
    public ICollection<StudentGuardian> StudentGuardians { get; set; } = new List<StudentGuardian>();
    public ICollection<StudentHalaqa> StudentHalaqas { get; set; } = new List<StudentHalaqa>();

    public ICollection<StudentCoCurriculum> StudentCoCurriculums { get; set; } = new List<StudentCoCurriculum>();

    public ICollection<StudentCommitteeMembership> CommitteeMemberships { get; set; } = new List<StudentCommitteeMembership>();
    public ICollection<StudentCommitteeManager> ManagedCommittees { get; set; } = new List<StudentCommitteeManager>();

    public ICollection<StudentActivityParticipation> ActivityParticipations { get; set; } = new List<StudentActivityParticipation>();

    public ICollection<Recitation> Recitations { get; set; } = new List<Recitation>();
    public ICollection<Preparation> Preparations { get; set; } = new List<Preparation>();
    public ICollection<Attendance> Attendances { get; set; } = new List<Attendance>();
}