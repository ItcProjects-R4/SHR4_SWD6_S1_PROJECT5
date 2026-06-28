using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using HalaqaEduManager.Application.Interfaces;
using HalaqaEduManager.Domain.Entities;
using HalaqaEduManager.Persistence.Context;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HalaqaEduManager.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class UsersController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IEmailService _emailService;
    private readonly ICurrentUserService _currentUserService;

    public UsersController(
        AppDbContext context, 
        IPasswordHasher passwordHasher, 
        IEmailService emailService,
        ICurrentUserService currentUserService)
    {
        _context = context;
        _passwordHasher = passwordHasher;
        _emailService = emailService;
        _currentUserService = currentUserService;
    }

    /// <summary>
    /// Admin creates a new user account — the account is activated immediately and
    /// the credentials (email + password) are sent to the user by email.
    /// </summary>
    [HttpPost("create")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<ActionResult<UserAdminDto>> CreateUser([FromBody] CreateUserRequest request)
    {
        var exists = await _context.ApplicationUsers
            .AnyAsync(u => u.Email == request.Email);

        if (exists)
            return BadRequest(new { message = "البريد الإلكتروني مسجّل مسبقاً." });

        var role = await _context.Roles
            .FirstOrDefaultAsync(r => r.Name == request.Role);

        if (role == null)
            return BadRequest(new { message = $"الدور '{request.Role}' غير موجود." });

        // Generate a random password if the admin didn't supply one
        var plainPassword = string.IsNullOrWhiteSpace(request.Password)
            ? GenerateRandomPassword()
            : request.Password;

        var hashedPassword = _passwordHasher.HashPassword(plainPassword);

        var user = new ApplicationUser
        {
            FirstName        = request.FirstName,
            LastName         = request.LastName,
            Email            = request.Email,
            PhoneNumber      = request.PhoneNumber,
            PasswordHash     = hashedPassword,
            IsActive         = true,          // immediately active — no OTP needed
            IsEmailVerified  = true,
            VerificationOtp  = null,
            VerificationOtpExpiry = null
        };

        user.UserRoles.Add(new UserRole { User = user, RoleId = role.Id });
        _context.ApplicationUsers.Add(user);

        // Auto-create the role-specific profile
        if (request.Role == "Student")
            _context.Set<Student>().Add(new Student
            {
                UserId = user.Id, FirstName = user.FirstName, LastName = user.LastName,
                DateOfBirth = new DateOnly(2010, 1, 1),
                Gender = HalaqaEduManager.Domain.Enums.Gender.Male,
                Level = 1, EnrollmentDate = DateOnly.FromDateTime(DateTime.UtcNow), IsActive = true
            });

        if (request.Role == "Teacher")
            _context.Set<Teacher>().Add(new Teacher
            {
                UserId = user.Id, FirstName = user.FirstName, LastName = user.LastName,
                DateOfBirth = new DateOnly(1990, 1, 1),
                ScientificLevel = "غير محدد",
                HireDate = DateOnly.FromDateTime(DateTime.UtcNow), IsActive = true
            });

        if (request.Role == "Guardian")
            _context.Set<Guardian>().Add(new Guardian
            {
                UserId = user.Id, FirstName = user.FirstName, LastName = user.LastName,
                DateOfBirth = new DateOnly(1985, 1, 1), IsActive = true
            });

        await _context.SaveChangesAsync();

        // Send credentials email
        try
        {
            var roleLabel = request.Role switch
            {
                "Teacher"  => "معلم",
                "Student"  => "طالب",
                "Guardian" => "ولي أمر",
                _          => request.Role
            };

            var emailBody = $@"
                <div style='font-family:Arial,sans-serif;max-width:600px;margin:0 auto;padding:24px;
                            border:1px solid #e0e0e0;border-radius:10px;direction:rtl'>
                    <h2 style='color:#2B6CB0;text-align:center'>مرحباً بك في منصة الحلقات القرآنية 📖</h2>
                    <p>تم إنشاء حسابك في المنصة كـ <strong>{roleLabel}</strong>. يمكنك تسجيل الدخول باستخدام البيانات التالية:</p>
                    <table style='width:100%;border-collapse:collapse;margin:20px 0'>
                        <tr><td style='padding:8px;background:#f7fafc;font-weight:bold;border:1px solid #e2e8f0'>البريد الإلكتروني</td>
                            <td style='padding:8px;border:1px solid #e2e8f0'>{request.Email}</td></tr>
                        <tr><td style='padding:8px;background:#f7fafc;font-weight:bold;border:1px solid #e2e8f0'>كلمة المرور</td>
                            <td style='padding:8px;border:1px solid #e2e8f0'><code style='font-size:18px;letter-spacing:2px'>{plainPassword}</code></td></tr>
                    </table>
                    <p style='color:#e53e3e;font-size:13px'>⚠️ يُنصح بتغيير كلمة المرور فور تسجيل دخولك الأول.</p>
                    <p style='text-align:center;margin-top:24px'>
                        <a href='http://localhost:5173/login'
                           style='background:#2B6CB0;color:white;padding:10px 28px;border-radius:6px;text-decoration:none;font-size:15px'>
                           تسجيل الدخول
                        </a>
                    </p>
                </div>";

            await _emailService.SendEmailAsync(user.Email, "بيانات دخولك إلى منصة الحلقات", emailBody);
        }
        catch
        {
            // Don't fail the request — user was created; email is best-effort
        }

        return Ok(new UserAdminDto
        {
            Id              = user.Id,
            FirstName       = user.FirstName,
            LastName        = user.LastName,
            Email           = user.Email,
            PhoneNumber     = user.PhoneNumber,
            IsActive        = user.IsActive,
            IsEmailVerified = user.IsEmailVerified,
            Roles           = new List<string> { role.Name }
        });
    }

    // Generates a random 10-char password like "Hq3#mP9xZw"
    private static string GenerateRandomPassword()
    {
        const string upper = "ABCDEFGHJKLMNPQRSTUVWXYZ";
        const string lower = "abcdefghijkmnpqrstuvwxyz";
        const string digits = "23456789";
        const string special = "@#$!";
        var rng = new Random();
        var chars = new char[10];
        chars[0] = upper[rng.Next(upper.Length)];
        chars[1] = lower[rng.Next(lower.Length)];
        chars[2] = digits[rng.Next(digits.Length)];
        chars[3] = special[rng.Next(special.Length)];
        var all = upper + lower + digits + special;
        for (var i = 4; i < 10; i++) chars[i] = all[rng.Next(all.Length)];
        return new string(chars.OrderBy(_ => rng.Next()).ToArray());
    }

    [HttpGet]
    [Authorize(Policy = "AdminOnly")]
    public async Task<ActionResult<List<UserAdminDto>>> GetAll()
    {
        var users = await _context.ApplicationUsers
            .Include(u => u.UserRoles)
            .ThenInclude(ur => ur.Role)
            .OrderBy(u => u.FirstName)
            .ToListAsync();

        var dtos = users.Select(u => new UserAdminDto
        {
            Id = u.Id,
            FirstName = u.FirstName,
            LastName = u.LastName,
            Email = u.Email,
            PhoneNumber = u.PhoneNumber,
            IsActive = u.IsActive,
            IsEmailVerified = u.IsEmailVerified,
            Roles = u.UserRoles.Select(ur => ur.Role.Name).ToList()
        }).ToList();

        return Ok(dtos);
    }

    [HttpPut("{id}/toggle-status")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<ActionResult<bool>> ToggleStatus(Guid id)
    {
        var user = await _context.ApplicationUsers.FindAsync(id);
        if (user == null)
        {
            return NotFound(new { message = "User not found." });
        }

        user.IsActive = !user.IsActive;
        await _context.SaveChangesAsync();
        return Ok(user.IsActive);
    }

    [HttpPut("{id}/roles")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<ActionResult<bool>> UpdateRoles(Guid id, [FromBody] List<string> roleNames)
    {
        var user = await _context.ApplicationUsers
            .Include(u => u.UserRoles)
            .FirstOrDefaultAsync(u => u.Id == id);

        if (user == null)
        {
            return NotFound(new { message = "User not found." });
        }

        // Get matching roles from DB
        var roles = await _context.Roles
            .Where(r => roleNames.Contains(r.Name))
            .ToListAsync();

        // Clear existing roles
        _context.UserRoles.RemoveRange(user.UserRoles);

        // Add new roles
        foreach (var role in roles)
        {
            user.UserRoles.Add(new UserRole
            {
                UserId = user.Id,
                RoleId = role.Id
            });
        }

        await _context.SaveChangesAsync();
        return Ok(true);
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult<bool>> Delete(Guid id)
    {
        var user = await _context.ApplicationUsers.FindAsync(id);
        if (user == null)
        {
            return NotFound(new { message = "User not found." });
        }

        _context.ApplicationUsers.Remove(user);
        await _context.SaveChangesAsync();
        return Ok(true);
    }

    [HttpGet("profile")]
    [Authorize]
    public async Task<ActionResult<UserProfileDto>> GetProfile()
    {
        var userId = _currentUserService.UserId;
        if (userId == null)
        {
            return Unauthorized(new { message = "المستخدم غير مصرح له." });
        }

        var user = await _context.ApplicationUsers
            .Include(u => u.UserRoles)
            .ThenInclude(ur => ur.Role)
            .FirstOrDefaultAsync(u => u.Id == userId);

        if (user == null)
        {
            return NotFound(new { message = "المستخدم غير موجود." });
        }

        var roles = user.UserRoles.Select(ur => ur.Role.Name).ToList();

        var profile = new UserProfileDto
        {
            UserId = user.Id,
            FirstName = user.FirstName,
            LastName = user.LastName,
            Email = user.Email,
            Roles = roles
        };

        if (roles.Contains("Student"))
        {
            var student = await _context.Set<Student>()
                .Include(s => s.StudentHalaqas)
                    .ThenInclude(sh => sh.Halaqa)
                        .ThenInclude(h => h.HalaqaTeachers)
                            .ThenInclude(ht => ht.Teacher)
                .Include(s => s.Attendances)
                    .ThenInclude(a => a.RecordedByTeacher)
                .Include(s => s.Recitations)
                    .ThenInclude(r => r.Surah)
                .Include(s => s.Recitations)
                    .ThenInclude(r => r.Teacher)
                .Include(s => s.Achievements)
                .FirstOrDefaultAsync(s => s.UserId == userId);

            if (student != null)
            {
                profile.StudentProfile = MapStudentProfile(student);
            }
        }

        if (roles.Contains("Teacher"))
        {
            var teacher = await _context.Set<Teacher>()
                .Include(t => t.HalaqaTeachers)
                    .ThenInclude(ht => ht.Halaqa)
                        .ThenInclude(h => h.StudentHalaqas)
                .FirstOrDefaultAsync(t => t.UserId == userId);

            if (teacher != null)
            {
                profile.TeacherProfile = new TeacherProfileDto
                {
                    TeacherId = teacher.Id,
                    ScientificLevel = teacher.ScientificLevel,
                    Halaqas = teacher.HalaqaTeachers.Select(ht => new TeacherHalaqaDetailDto
                    {
                        HalaqaId = ht.HalaqaId,
                        Name = ht.Halaqa.Name,
                        Description = ht.Halaqa.Description,
                        Role = ht.Role.ToString(),
                        IsActive = ht.Halaqa.IsActive,
                        StudentCount = ht.Halaqa.StudentHalaqas.Count(sh => sh.IsCurrent)
                    }).ToList()
                };
            }
        }

        if (roles.Contains("Guardian"))
        {
            var guardian = await _context.Set<Guardian>()
                .Include(g => g.StudentGuardians)
                    .ThenInclude(sg => sg.Student)
                        .ThenInclude(s => s.StudentHalaqas)
                            .ThenInclude(sh => sh.Halaqa)
                                .ThenInclude(h => h.HalaqaTeachers)
                                    .ThenInclude(ht => ht.Teacher)
                .Include(g => g.StudentGuardians)
                    .ThenInclude(sg => sg.Student)
                        .ThenInclude(s => s.Attendances)
                            .ThenInclude(a => a.RecordedByTeacher)
                .Include(g => g.StudentGuardians)
                    .ThenInclude(sg => sg.Student)
                        .ThenInclude(s => s.Recitations)
                            .ThenInclude(r => r.Surah)
                .Include(g => g.StudentGuardians)
                    .ThenInclude(sg => sg.Student)
                        .ThenInclude(s => s.Recitations)
                            .ThenInclude(r => r.Teacher)
                .Include(g => g.StudentGuardians)
                    .ThenInclude(sg => sg.Student)
                        .ThenInclude(s => s.Achievements)
                .FirstOrDefaultAsync(g => g.UserId == userId);

            if (guardian != null)
            {
                profile.GuardianProfile = new GuardianProfileDto
                {
                    GuardianId = guardian.Id,
                    Children = guardian.StudentGuardians.Select(sg => new ChildProfileDto
                    {
                        StudentId = sg.StudentId,
                        FirstName = sg.Student.FirstName,
                        LastName = sg.Student.LastName,
                        RelationshipType = sg.RelationshipType.ToString(),
                        Profile = MapStudentProfile(sg.Student)
                    }).ToList()
                };
            }
        }

        return Ok(profile);
    }

    private static StudentProfileDto MapStudentProfile(Student student)
    {
        return new StudentProfileDto
        {
            StudentId = student.Id,
            Level = student.Level,
            EnrollmentDate = student.EnrollmentDate,
            IsActive = student.IsActive,
            Halaqas = student.StudentHalaqas.Select(sh => new StudentHalaqaDetailDto
            {
                HalaqaId = sh.HalaqaId,
                HalaqaName = sh.Halaqa.Name,
                Description = sh.Halaqa.Description,
                JoinDate = sh.JoinDate,
                LeaveDate = sh.LeaveDate,
                IsCurrent = sh.IsCurrent,
                Teachers = sh.Halaqa.HalaqaTeachers
                    .Where(ht => ht.IsActive)
                    .Select(ht => ht.Teacher != null ? $"{ht.Teacher.FirstName} {ht.Teacher.LastName}" : "Unknown")
                    .ToList()
            }).ToList(),
            Attendances = student.Attendances.OrderByDescending(a => a.AttendanceDate).Select(a => new StudentAttendanceDetailDto
            {
                Id = a.Id,
                AttendanceDate = a.AttendanceDate,
                Status = a.Status.ToString(),
                Notes = a.Notes,
                RecordedByTeacherName = a.RecordedByTeacher != null ? $"{a.RecordedByTeacher.FirstName} {a.RecordedByTeacher.LastName}" : null
            }).ToList(),
            Recitations = student.Recitations.OrderByDescending(r => r.RecitationDate).Select(r => new StudentRecitationDetailDto
            {
                Id = r.Id,
                SurahName = r.Surah.NameArabic,
                StartingAyah = r.StartingAyah,
                EndingAyah = r.EndingAyah,
                Type = r.Type.ToString(),
                Grade = r.Grade,
                Notes = r.Notes,
                RecitationDate = r.RecitationDate,
                TeacherName = r.Teacher != null ? $"{r.Teacher.FirstName} {r.Teacher.LastName}" : "Unknown"
            }).ToList(),
            Achievements = student.Achievements.OrderByDescending(ac => ac.DateAwarded).Select(ac => new StudentAchievementDetailDto
            {
                Id = ac.Id,
                Title = ac.Description,
                AchievementType = ac.AchievementType.ToString(),
                Description = ac.Description,
                AchievementDate = ac.DateAwarded
            }).ToList()
        };
    }
}

public class UserProfileDto
{
    public Guid UserId { get; set; }
    public string FirstName { get; set; } = null!;
    public string LastName { get; set; } = null!;
    public string Email { get; set; } = null!;
    public List<string> Roles { get; set; } = new();
    
    public StudentProfileDto? StudentProfile { get; set; }
    public TeacherProfileDto? TeacherProfile { get; set; }
    public GuardianProfileDto? GuardianProfile { get; set; }
}

public class StudentProfileDto
{
    public Guid StudentId { get; set; }
    public int Level { get; set; }
    public DateOnly EnrollmentDate { get; set; }
    public bool IsActive { get; set; }
    public List<StudentHalaqaDetailDto> Halaqas { get; set; } = new();
    public List<StudentAttendanceDetailDto> Attendances { get; set; } = new();
    public List<StudentRecitationDetailDto> Recitations { get; set; } = new();
    public List<StudentAchievementDetailDto> Achievements { get; set; } = new();
}

public class StudentHalaqaDetailDto
{
    public Guid HalaqaId { get; set; }
    public string HalaqaName { get; set; } = null!;
    public string? Description { get; set; }
    public DateOnly JoinDate { get; set; }
    public DateOnly? LeaveDate { get; set; }
    public bool IsCurrent { get; set; }
    public List<string> Teachers { get; set; } = new();
}

public class StudentAttendanceDetailDto
{
    public Guid Id { get; set; }
    public DateOnly AttendanceDate { get; set; }
    public string Status { get; set; } = null!;
    public string? Notes { get; set; }
    public string? RecordedByTeacherName { get; set; }
}

public class StudentRecitationDetailDto
{
    public Guid Id { get; set; }
    public string SurahName { get; set; } = null!;
    public int StartingAyah { get; set; }
    public int EndingAyah { get; set; }
    public string Type { get; set; } = null!;
    public decimal Grade { get; set; }
    public string? Notes { get; set; }
    public DateTime RecitationDate { get; set; }
    public string TeacherName { get; set; } = null!;
}

public class StudentAchievementDetailDto
{
    public Guid Id { get; set; }
    public string Title { get; set; } = null!;
    public string AchievementType { get; set; } = null!;
    public string? Description { get; set; }
    public DateOnly AchievementDate { get; set; }
}

public class TeacherProfileDto
{
    public Guid TeacherId { get; set; }
    public string ScientificLevel { get; set; } = null!;
    public List<TeacherHalaqaDetailDto> Halaqas { get; set; } = new();
}

public class TeacherHalaqaDetailDto
{
    public Guid HalaqaId { get; set; }
    public string Name { get; set; } = null!;
    public string? Description { get; set; }
    public int StudentCount { get; set; }
    public string Role { get; set; } = null!;
    public bool IsActive { get; set; }
}

public class GuardianProfileDto
{
    public Guid GuardianId { get; set; }
    public List<ChildProfileDto> Children { get; set; } = new();
}

public class ChildProfileDto
{
    public Guid StudentId { get; set; }
    public string FirstName { get; set; } = null!;
    public string LastName { get; set; } = null!;
    public string RelationshipType { get; set; } = null!;
    public StudentProfileDto Profile { get; set; } = null!;
}

public class UserAdminDto
{
    public Guid Id { get; set; }
    public string FirstName { get; set; } = default!;
    public string LastName { get; set; } = default!;
    public string Email { get; set; } = default!;
    public string? PhoneNumber { get; set; }
    public bool IsActive { get; set; }
    public bool IsEmailVerified { get; set; }
    public List<string> Roles { get; set; } = new();
}

public class CreateUserRequest
{
    public string FirstName { get; set; } = default!;
    public string LastName { get; set; } = default!;
    public string Email { get; set; } = default!;
    public string? PhoneNumber { get; set; }
    /// <summary>Optional — if empty a secure random password is generated.</summary>
    public string? Password { get; set; }
    /// <summary>One of: Admin, Teacher, Student, Guardian</summary>
    public string Role { get; set; } = "Student";
}
