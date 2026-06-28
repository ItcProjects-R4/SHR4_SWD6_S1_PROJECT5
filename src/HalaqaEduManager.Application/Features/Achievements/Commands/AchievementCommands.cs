using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using HalaqaEduManager.Application.DTOs;
using HalaqaEduManager.Application.Exceptions;
using HalaqaEduManager.Application.Interfaces;
using HalaqaEduManager.Domain.Entities;
using HalaqaEduManager.Domain.Enums;
using MediatR;

namespace HalaqaEduManager.Application.Features.Achievements.Commands;

// ───── Create Achievement ─────
public record CreateAchievementCommand(
    Guid StudentId,
    AchievementType AchievementType,
    string Description,
    DateOnly DateAwarded,
    string? Notes) : IRequest<StudentAchievementDto>;

public class CreateAchievementCommandHandler : IRequestHandler<CreateAchievementCommand, StudentAchievementDto>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;

    public CreateAchievementCommandHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUserService)
    {
        _unitOfWork = unitOfWork;
        _currentUserService = currentUserService;
    }

    public async Task<StudentAchievementDto> Handle(CreateAchievementCommand request, CancellationToken cancellationToken)
    {
        var student = await _unitOfWork.Repository<Student>().GetByIdAsync(request.StudentId, cancellationToken);
        if (student == null)
            throw new NotFoundException(nameof(Student), request.StudentId);

        // Authorization check: Teacher can only record for students in their assigned halaqas
        var isTeacher = _currentUserService.HasRole("Teacher");
        var isAdmin = _currentUserService.HasRole("Admin");

        if (isTeacher && !isAdmin)
        {
            var teachers = await _unitOfWork.Repository<Teacher>().GetAsync(
                predicate: t => t.UserId == _currentUserService.UserId,
                cancellationToken: cancellationToken);
            
            var teacher = teachers.FirstOrDefault();
            if (teacher == null)
                throw new BadRequestException("Teacher profile not found.");

            var studentHalaqas = await _unitOfWork.Repository<StudentHalaqa>().GetAsync(
                predicate: sh => sh.StudentId == request.StudentId && sh.IsCurrent,
                cancellationToken: cancellationToken);

            var teacherHalaqas = await _unitOfWork.Repository<HalaqaTeacher>().GetAsync(
                predicate: ht => ht.TeacherId == teacher.Id && ht.IsActive,
                cancellationToken: cancellationToken);

            var hasCommonHalaqa = studentHalaqas.Any(sh => teacherHalaqas.Any(th => th.HalaqaId == sh.HalaqaId));
            if (!hasCommonHalaqa)
            {
                throw new BadRequestException("Teacher is not authorized to record achievement for this student. They must be assigned to the same halaqa.");
            }
        }

        var achievement = new StudentAchievement
        {
            StudentId = request.StudentId,
            AchievementType = request.AchievementType,
            Description = request.Description,
            DateAwarded = request.DateAwarded,
            Notes = request.Notes
        };

        await _unitOfWork.Repository<StudentAchievement>().AddAsync(achievement, cancellationToken);

        // Get student guardian details to notify guardians
        var studentGuardians = await _unitOfWork.Repository<StudentGuardian>().GetAsync(
            predicate: sg => sg.StudentId == request.StudentId,
            includeString: "Guardian",
            cancellationToken: cancellationToken);

        // ─── إشعار للطالب عند تسجيل إنجاز له ───────────────────────────────
        if (student.UserId.HasValue)
        {
            var studentNotification = new Notification
            {
                UserId = student.UserId.Value,
                Title = "تهانينا! إنجاز جديد 🏆",
                Message = $"تم تسجيل إنجاز جديد لك: {request.Description} (نوع الإنجاز: {GetAchievementTypeArabic(request.AchievementType)}) بتاريخ {request.DateAwarded:yyyy/MM/dd}.",
                Type = NotificationType.AchievementAwarded,
                IsRead = false
            };
            await _unitOfWork.Repository<Notification>().AddAsync(studentNotification, cancellationToken);
        }

        // ─── إشعار لولي الأمر عند تسجيل إنجاز للطالب ───────────────────────────────
        foreach (var sg in studentGuardians)
        {
            if (sg.Guardian != null && sg.Guardian.UserId.HasValue)
            {
                var guardianNotification = new Notification
                {
                    UserId = sg.Guardian.UserId.Value,
                    Title = $"إنجاز جديد لولدك {student.FirstName} 🏆",
                    Message = $"تم تسجيل إنجاز جديد لولدك {student.FirstName} {student.LastName}: {request.Description} (نوع الإنجاز: {GetAchievementTypeArabic(request.AchievementType)}) بتاريخ {request.DateAwarded:yyyy/MM/dd}.",
                    Type = NotificationType.AchievementAwarded,
                    IsRead = false
                };
                await _unitOfWork.Repository<Notification>().AddAsync(guardianNotification, cancellationToken);
            }
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new StudentAchievementDto
        {
            Id = achievement.Id,
            StudentId = student.Id,
            StudentName = $"{student.FirstName} {student.LastName}",
            AchievementType = achievement.AchievementType,
            Description = achievement.Description,
            DateAwarded = achievement.DateAwarded,
            Notes = achievement.Notes,
            CreatedAt = achievement.CreatedAt
        };
    }

    private string GetAchievementTypeArabic(AchievementType type)
    {
        return type switch
        {
            AchievementType.SurahCompletion => "ختم سورة",
            AchievementType.JuzCompletion => "ختم جزء",
            AchievementType.FullQuranCompletion => "ختم القرآن الكريم كاملًا",
            AchievementType.ActivityExcellence => "تميز في نشاط",
            AchievementType.AttendanceExcellence => "تميز في الحضور",
            AchievementType.RecitationExcellence => "تميز في التسميع",
            AchievementType.CommitteeLeadership => "قيادة لجنة",
            _ => "أخرى"
        };
    }
}

// ───── Update Achievement ─────
public record UpdateAchievementCommand(
    Guid Id,
    Guid StudentId,
    AchievementType AchievementType,
    string Description,
    DateOnly DateAwarded,
    string? Notes) : IRequest<StudentAchievementDto>;

public class UpdateAchievementCommandHandler : IRequestHandler<UpdateAchievementCommand, StudentAchievementDto>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;

    public UpdateAchievementCommandHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUserService)
    {
        _unitOfWork = unitOfWork;
        _currentUserService = currentUserService;
    }

    public async Task<StudentAchievementDto> Handle(UpdateAchievementCommand request, CancellationToken cancellationToken)
    {
        var achievements = await _unitOfWork.Repository<StudentAchievement>().GetAsync(
            predicate: a => a.Id == request.Id,
            includeString: "Student",
            cancellationToken: cancellationToken);

        var achievement = achievements.FirstOrDefault();
        if (achievement == null)
            throw new NotFoundException(nameof(StudentAchievement), request.Id);

        // Authorization check: Teacher can only edit achievements for students in their assigned halaqas
        var isTeacher = _currentUserService.HasRole("Teacher");
        var isAdmin = _currentUserService.HasRole("Admin");

        if (isTeacher && !isAdmin)
        {
            var teachers = await _unitOfWork.Repository<Teacher>().GetAsync(
                predicate: t => t.UserId == _currentUserService.UserId,
                cancellationToken: cancellationToken);
            
            var teacher = teachers.FirstOrDefault();
            if (teacher == null)
                throw new BadRequestException("Teacher profile not found.");

            var studentHalaqas = await _unitOfWork.Repository<StudentHalaqa>().GetAsync(
                predicate: sh => sh.StudentId == achievement.StudentId && sh.IsCurrent,
                cancellationToken: cancellationToken);

            var teacherHalaqas = await _unitOfWork.Repository<HalaqaTeacher>().GetAsync(
                predicate: ht => ht.TeacherId == teacher.Id && ht.IsActive,
                cancellationToken: cancellationToken);

            var hasCommonHalaqa = studentHalaqas.Any(sh => teacherHalaqas.Any(th => th.HalaqaId == sh.HalaqaId));
            if (!hasCommonHalaqa)
            {
                throw new BadRequestException("Teacher is not authorized to edit achievement for this student. They must be assigned to the same halaqa.");
            }
        }

        achievement.AchievementType = request.AchievementType;
        achievement.Description = request.Description;
        achievement.DateAwarded = request.DateAwarded;
        achievement.Notes = request.Notes;
        achievement.UpdatedAt = DateTime.UtcNow;

        _unitOfWork.Repository<StudentAchievement>().Update(achievement);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new StudentAchievementDto
        {
            Id = achievement.Id,
            StudentId = achievement.StudentId,
            StudentName = $"{achievement.Student.FirstName} {achievement.Student.LastName}",
            AchievementType = achievement.AchievementType,
            Description = achievement.Description,
            DateAwarded = achievement.DateAwarded,
            Notes = achievement.Notes,
            CreatedAt = achievement.CreatedAt
        };
    }
}

// ───── Delete Achievement ─────
public record DeleteAchievementCommand(Guid Id) : IRequest<bool>;

public class DeleteAchievementCommandHandler : IRequestHandler<DeleteAchievementCommand, bool>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;

    public DeleteAchievementCommandHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUserService)
    {
        _unitOfWork = unitOfWork;
        _currentUserService = currentUserService;
    }

    public async Task<bool> Handle(DeleteAchievementCommand request, CancellationToken cancellationToken)
    {
        var achievements = await _unitOfWork.Repository<StudentAchievement>().GetAsync(
            predicate: a => a.Id == request.Id,
            cancellationToken: cancellationToken);

        var achievement = achievements.FirstOrDefault();
        if (achievement == null)
            throw new NotFoundException(nameof(StudentAchievement), request.Id);

        // Authorization check: Teacher can only delete achievements for students in their assigned halaqas
        var isTeacher = _currentUserService.HasRole("Teacher");
        var isAdmin = _currentUserService.HasRole("Admin");

        if (isTeacher && !isAdmin)
        {
            var teachers = await _unitOfWork.Repository<Teacher>().GetAsync(
                predicate: t => t.UserId == _currentUserService.UserId,
                cancellationToken: cancellationToken);
            
            var teacher = teachers.FirstOrDefault();
            if (teacher == null)
                throw new BadRequestException("Teacher profile not found.");

            var studentHalaqas = await _unitOfWork.Repository<StudentHalaqa>().GetAsync(
                predicate: sh => sh.StudentId == achievement.StudentId && sh.IsCurrent,
                cancellationToken: cancellationToken);

            var teacherHalaqas = await _unitOfWork.Repository<HalaqaTeacher>().GetAsync(
                predicate: ht => ht.TeacherId == teacher.Id && ht.IsActive,
                cancellationToken: cancellationToken);

            var hasCommonHalaqa = studentHalaqas.Any(sh => teacherHalaqas.Any(th => th.HalaqaId == sh.HalaqaId));
            if (!hasCommonHalaqa)
            {
                throw new BadRequestException("Teacher is not authorized to delete achievement for this student. They must be assigned to the same halaqa.");
            }
        }

        _unitOfWork.Repository<StudentAchievement>().Delete(achievement);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return true;
    }
}
