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

namespace HalaqaEduManager.Application.Features.Teachers.Queries;

public record GetTeacherByIdQuery(Guid Id) : IRequest<TeacherDto>;

public record GetTeachersListQuery() : IRequest<List<TeacherDto>>;

public class GetTeachersQueryHandlers : 
    IRequestHandler<GetTeacherByIdQuery, TeacherDto>,
    IRequestHandler<GetTeachersListQuery, List<TeacherDto>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetTeachersQueryHandlers(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<TeacherDto> Handle(GetTeacherByIdQuery request, CancellationToken cancellationToken)
    {
        var teachers = await _unitOfWork.Repository<Teacher>().GetAsync(
            predicate: t => t.Id == request.Id,
            includeString: "PhoneNumbers,ScientificAchievements",
            cancellationToken: cancellationToken);

        var teacher = teachers.FirstOrDefault();
        if (teacher == null)
        {
            throw new NotFoundException("Teacher not found.");
        }

        return MapToDto(teacher);
    }

    public async Task<List<TeacherDto>> Handle(GetTeachersListQuery request, CancellationToken cancellationToken)
    {
        var teachers = await _unitOfWork.Repository<Teacher>().GetAsync(
            includeString: "PhoneNumbers,ScientificAchievements",
            cancellationToken: cancellationToken);

        return teachers.Select(MapToDto).ToList();
    }

    private static TeacherDto MapToDto(Teacher teacher)
    {
        return new TeacherDto
        {
            Id = teacher.Id,
            UserId = teacher.UserId,
            FirstName = teacher.FirstName,
            LastName = teacher.LastName,
            DateOfBirth = teacher.DateOfBirth,
            ScientificLevel = teacher.ScientificLevel,
            HireDate = teacher.HireDate,
            IsActive = teacher.IsActive,
            PhoneNumbers = teacher.PhoneNumbers.Select(p => p.PhoneNumber).ToList(),
            ScientificAchievements = teacher.ScientificAchievements.Select(a => new TeacherScientificAchievementDto
            {
                Title = a.Title,
                Description = a.Description,
                AchievementDate = a.AchievementDate
            }).ToList()
        };
    }
}
