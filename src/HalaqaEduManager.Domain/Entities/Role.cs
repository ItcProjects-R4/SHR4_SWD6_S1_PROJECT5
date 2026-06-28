using HalaqaEduManager.Domain.Common;

namespace HalaqaEduManager.Domain.Entities;

public class Role : BaseEntity
{
    public string Name { get; set; } = default!;

    public ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();
}