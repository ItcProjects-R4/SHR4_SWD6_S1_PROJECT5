namespace HalaqaEduManager.Application.DTOs;

public class AuthResponse
{
    public Guid UserId { get; set; }
    public string FirstName { get; set; } = default!;
    public string LastName { get; set; } = default!;
    public string Email { get; set; } = default!;
    public string? Token { get; set; }
    public List<string> Roles { get; set; } = new();
}
