using HalaqaEduManager.Domain.Common;

namespace HalaqaEduManager.Domain.Entities;

public class GuardianPhoneNumber : BaseEntity
{
    public Guid GuardianId { get; set; }
    public Guardian Guardian { get; set; } = default!;

    public string PhoneNumber { get; set; } = default!;
    public bool IsPrimary { get; set; }
}