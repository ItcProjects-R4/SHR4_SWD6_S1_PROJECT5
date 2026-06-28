using HalaqaEduManager.Domain.Common;

namespace HalaqaEduManager.Domain.Entities;

public class Teacher : ActiveSoftDeletableEntity
{
    public Guid? UserId { get; set; }
    public ApplicationUser? User { get; set; }

    public string FirstName { get; set; } = default!;
    public string LastName { get; set; } = default!;
    public DateOnly DateOfBirth { get; set; }

    public string ScientificLevel { get; set; } = default!;
    public DateOnly HireDate { get; set; }

    public ICollection<TeacherPhoneNumber> PhoneNumbers { get; set; } = new List<TeacherPhoneNumber>();
    public ICollection<TeacherScientificAchievement> ScientificAchievements { get; set; } = new List<TeacherScientificAchievement>();

    public ICollection<HalaqaTeacher> HalaqaTeachers { get; set; } = new List<HalaqaTeacher>();
    public ICollection<TeacherCoCurriculum> TeacherCoCurriculums { get; set; } = new List<TeacherCoCurriculum>();

    public ICollection<Recitation> Recitations { get; set; } = new List<Recitation>();
    public ICollection<Preparation> Preparations { get; set; } = new List<Preparation>();
    public ICollection<Attendance> RecordedAttendances { get; set; } = new List<Attendance>();

    public ICollection<TeacherSupervision> SupervisionsGiven { get; set; } = new List<TeacherSupervision>();
    public ICollection<TeacherSupervision> SupervisionsReceived { get; set; } = new List<TeacherSupervision>();
}