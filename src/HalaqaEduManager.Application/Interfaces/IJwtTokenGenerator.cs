using HalaqaEduManager.Domain.Entities;

namespace HalaqaEduManager.Application.Interfaces;

public interface IJwtTokenGenerator
{
    string GenerateToken(ApplicationUser user);
}
