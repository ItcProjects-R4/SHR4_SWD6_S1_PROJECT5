using HalaqaEduManager.Domain.Common;
using HalaqaEduManager.Domain.Enums;

namespace HalaqaEduManager.Domain.Entities;

public class Notification : AuditableEntity
{
    public Guid UserId { get; set; }
    public ApplicationUser User { get; set; } = default!;

    public string Title { get; set; } = default!;
    public string Message { get; set; } = default!;

    public NotificationType Type { get; set; }

    public bool IsRead { get; set; }
    public DateTime? ReadAt { get; set; }
}