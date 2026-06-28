using HalaqaEduManager.Domain.Common;

namespace HalaqaEduManager.Domain.Entities;

public class ApplicationUser : AuditableEntity
{
    public string FirstName { get; set; } = default!;
    public string LastName { get; set; } = default!;
    public string Email { get; set; } = default!;
    public string PasswordHash { get; set; } = default!;
    public string? PhoneNumber { get; set; }

    public bool IsActive { get; set; } = true;
    public bool IsEmailVerified { get; set; } = false;
    public string? VerificationOtp { get; set; }
    public DateTime? VerificationOtpExpiry { get; set; }
    public string? ResetPasswordOtp { get; set; }
    public DateTime? ResetPasswordOtpExpiry { get; set; }

    public Teacher? Teacher { get; set; }
    public Student? Student { get; set; }
    public Guardian? Guardian { get; set; }

    public ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();
    public ICollection<Notification> Notifications { get; set; } = new List<Notification>();
}