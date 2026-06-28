using System.Security.Claims;

namespace HalaqaEduManager.Application.Interfaces;

public interface ICurrentUserService
{
    Guid? UserId { get; }
    string? Email { get; }
    bool IsAuthenticated { get;
    }
    bool HasRole(string role);
    bool HasAnyRole(params string[] roles);
}
