using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using HalaqaEduManager.Application.DTOs;
using HalaqaEduManager.Application.Exceptions;
using HalaqaEduManager.Application.Interfaces;
using HalaqaEduManager.Domain.Entities;
using MediatR;

namespace HalaqaEduManager.Application.Features.Achievements.Queries;

// ───── Get Achievement By Id ─────
public record GetAchievementByIdQuery(Guid Id) : IRequest<StudentAchievementDto>;

// ───── Get All Achievements ─────
public record GetAchievementsListQuery() : IRequest<List<StudentAchievementDto>>;

// ───── Get Achievements By Student Id ─────
public record GetAchievementsByStudentQuery(Guid StudentId) : IRequest<List<StudentAchievementDto>>;

// ───── Get Achievements By Teacher's Students ─────
public record GetAchievementsByTeacherQuery(Guid TeacherId) : IRequest<List<StudentAchievementDto>>;

public class AchievementQueryHandlers :
    IRequestHandler<GetAchievementByIdQuery, StudentAchievementDto>,
    IRequestHandler<GetAchievementsListQuery, List<StudentAchievementDto>>,
    IRequestHandler<GetAchievementsByStudentQuery, List<StudentAchievementDto>>,
    IRequestHandler<GetAchievementsByTeacherQuery, List<StudentAchievementDto>>
{
    private readonly IUnitOfWork _unitOfWork;

    public AchievementQueryHandlers(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<StudentAchievementDto> Handle(GetAchievementByIdQuery request, CancellationToken cancellationToken)
    {
        var achievements = await _unitOfWork.Repository<StudentAchievement>().GetAsync(
            predicate: a => a.Id == request.Id,
            includeString: "Student",
            cancellationToken: cancellationToken);

        var achievement = achievements.FirstOrDefault();
        if (achievement == null)
            throw new NotFoundException(nameof(StudentAchievement), request.Id);

        return MapToDto(achievement);
    }

    public async Task<List<StudentAchievementDto>> Handle(GetAchievementsListQuery request, CancellationToken cancellationToken)
    {
        var achievements = await _unitOfWork.Repository<StudentAchievement>().GetAsync(
            includeString: "Student",
            orderBy: q => q.OrderByDescending(a => a.DateAwarded),
            cancellationToken: cancellationToken);

        return achievements.Select(MapToDto).ToList();
    }

    public async Task<List<StudentAchievementDto>> Handle(GetAchievementsByStudentQuery request, CancellationToken cancellationToken)
    {
        var achievements = await _unitOfWork.Repository<StudentAchievement>().GetAsync(
            predicate: a => a.StudentId == request.StudentId,
            includeString: "Student",
            orderBy: q => q.OrderByDescending(a => a.DateAwarded),
            cancellationToken: cancellationToken);

        return achievements.Select(MapToDto).ToList();
    }

    public async Task<List<StudentAchievementDto>> Handle(GetAchievementsByTeacherQuery request, CancellationToken cancellationToken)
    {
        // Get all halaqas that the teacher is assigned to
        var teacherHalaqas = await _unitOfWork.Repository<HalaqaTeacher>().GetAsync(
            predicate: ht => ht.TeacherId == request.TeacherId,
            cancellationToken: cancellationToken);

        var halaqaIds = teacherHalaqas.Select(h => h.HalaqaId).ToList();

        // Get all students in those halaqas (currently enrolled)
        var studentHalaqas = await _unitOfWork.Repository<StudentHalaqa>().GetAsync(
            predicate: sh => halaqaIds.Contains(sh.HalaqaId) && sh.IsCurrent,
            cancellationToken: cancellationToken);

        var studentIds = studentHalaqas.Select(sh => sh.StudentId).Distinct().ToList();

        if (!studentIds.Any())
            return new List<StudentAchievementDto>();

        // Get achievements for those students
        var achievements = await _unitOfWork.Repository<StudentAchievement>().GetAsync(
            predicate: a => studentIds.Contains(a.StudentId),
            includeString: "Student",
            orderBy: q => q.OrderByDescending(a => a.DateAwarded),
            cancellationToken: cancellationToken);

        return achievements.Select(MapToDto).ToList();
    }

    private static StudentAchievementDto MapToDto(StudentAchievement achievement)
    {
        return new StudentAchievementDto
        {
            Id = achievement.Id,
            StudentId = achievement.StudentId,
            StudentName = achievement.Student != null ? $"{achievement.Student.FirstName} {achievement.Student.LastName}" : "Unknown",
            AchievementType = achievement.AchievementType,
            Description = achievement.Description,
            DateAwarded = achievement.DateAwarded,
            Notes = achievement.Notes,
            CreatedAt = achievement.CreatedAt
        };
    }
}
