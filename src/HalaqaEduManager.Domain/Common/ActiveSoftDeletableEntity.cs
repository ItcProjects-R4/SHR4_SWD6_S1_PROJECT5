namespace HalaqaEduManager.Domain.Common;

public abstract class ActiveSoftDeletableEntity : SoftDeletableEntity
{
    public bool IsActive { get; set; } = true;
}