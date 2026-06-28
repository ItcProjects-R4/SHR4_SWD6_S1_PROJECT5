using HalaqaEduManager.Domain.Common;

namespace HalaqaEduManager.Domain.Entities;

public class Guardian : ActiveSoftDeletableEntity
{
    public Guid? UserId { get; set; }
    public ApplicationUser? User { get; set; }

    public string FirstName { get; set; } = default!;
    public string LastName { get; set; } = default!;
    public DateOnly DateOfBirth { get; set; }

    public ICollection<GuardianPhoneNumber> PhoneNumbers { get; set; } = new List<GuardianPhoneNumber>();
    public ICollection<StudentGuardian> StudentGuardians { get; set; } = new List<StudentGuardian>();
}