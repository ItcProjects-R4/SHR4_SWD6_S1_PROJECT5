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

namespace HalaqaEduManager.Application.Features.Halaqas.Queries;

public record GetHalaqaByIdQuery(Guid Id) : IRequest<HalaqaDto>;

public record GetHalaqasListQuery(Guid? TeacherUserId = null) : IRequest<List<HalaqaDto>>;

public class GetHalaqasQueryHandlers :
    IRequestHandler<GetHalaqaByIdQuery, HalaqaDto>,
    IRequestHandler<GetHalaqasListQuery, List<HalaqaDto>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetHalaqasQueryHandlers(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<HalaqaDto> Handle(GetHalaqaByIdQuery request, CancellationToken cancellationToken)
    {
        var halaqas = await _unitOfWork.Repository<Halaqa>().GetAsync(
            predicate: h => h.Id == request.Id,
            includeString: "HalaqaTeachers.Teacher,StudentHalaqas.Student",
            cancellationToken: cancellationToken);

        var halaqa = halaqas.FirstOrDefault();
        if (halaqa == null)
        {
            throw new NotFoundException("Halaqa not found.");
        }

        return MapToDto(halaqa);
    }

    public async Task<List<HalaqaDto>> Handle(GetHalaqasListQuery request, CancellationToken cancellationToken)
    {
        IReadOnlyList<Halaqa> halaqas;

        if (request.TeacherUserId.HasValue)
        {
            // Find the teacher by their UserId
            var teachers = await _unitOfWork.Repository<Teacher>().GetAsync(
                predicate: t => t.UserId == request.TeacherUserId.Value,
                cancellationToken: cancellationToken);
            
            var teacher = teachers.FirstOrDefault();
            if (teacher == null)
            {
                return new List<HalaqaDto>();
            }

            // Get only the halaqas where this teacher is assigned and active
            halaqas = await _unitOfWork.Repository<Halaqa>().GetAsync(
                predicate: h => h.HalaqaTeachers.Any(ht => ht.TeacherId == teacher.Id && ht.IsActive),
                includeString: "HalaqaTeachers.Teacher,StudentHalaqas.Student",
                cancellationToken: cancellationToken);
        }
        else
        {
            halaqas = await _unitOfWork.Repository<Halaqa>().GetAsync(
                includeString: "HalaqaTeachers.Teacher,StudentHalaqas.Student",
                cancellationToken: cancellationToken);
        }

        return halaqas.Select(MapToDto).ToList();
    }

    private static HalaqaDto MapToDto(Halaqa halaqa)
    {
        return new HalaqaDto
        {
            Id = halaqa.Id,
            Name = halaqa.Name,
            Description = halaqa.Description,
            GenderType = halaqa.GenderType,
            Capacity = halaqa.Capacity,
            IsActive = halaqa.IsActive,
            Teachers = halaqa.HalaqaTeachers.Select(ht => new HalaqaTeacherDto
            {
                TeacherId = ht.TeacherId,
                TeacherName = ht.Teacher != null ? $"{ht.Teacher.FirstName} {ht.Teacher.LastName}" : "Unknown",
                Role = ht.Role,
                StartDate = ht.StartDate,
                EndDate = ht.EndDate,
                IsActive = ht.IsActive
            }).ToList(),
            Students = halaqa.StudentHalaqas.Select(sh => new HalaqaStudentDto
            {
                StudentId = sh.StudentId,
                StudentName = sh.Student != null ? $"{sh.Student.FirstName} {sh.Student.LastName}" : "Unknown",
                JoinDate = sh.JoinDate,
                LeaveDate = sh.LeaveDate,
                IsCurrent = sh.IsCurrent
            }).ToList()
        };
    }
}
