using HalaqaEduManager.Domain.Common;

namespace HalaqaEduManager.Domain.Entities;

public class TeacherPhoneNumber : BaseEntity
{
    public Guid TeacherId { get; set; }
    public Teacher Teacher { get; set; } = default!;

    public string PhoneNumber { get; set; } = default!;
    public bool IsPrimary { get; set; }
}