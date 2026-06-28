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

namespace HalaqaEduManager.Application.Features.CoCurriculums.Queries;

public record GetCoCurriculumByIdQuery(Guid Id) : IRequest<CoCurriculumDto>;

public record GetCoCurriculumsListQuery() : IRequest<List<CoCurriculumDto>>;

public class GetCoCurriculumsQueryHandlers :
    IRequestHandler<GetCoCurriculumByIdQuery, CoCurriculumDto>,
    IRequestHandler<GetCoCurriculumsListQuery, List<CoCurriculumDto>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetCoCurriculumsQueryHandlers(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<CoCurriculumDto> Handle(GetCoCurriculumByIdQuery request, CancellationToken cancellationToken)
    {
        var items = await _unitOfWork.Repository<CoCurriculum>().GetAsync(
            predicate: c => c.Id == request.Id,
            includeString: "TeacherCoCurriculums.Teacher,StudentCoCurriculums.Student",
            cancellationToken: cancellationToken);

        var item = items.FirstOrDefault();
        if (item == null)
        {
            throw new NotFoundException("Co-Curriculum not found.");
        }

        return MapToDto(item);
    }

    public async Task<List<CoCurriculumDto>> Handle(GetCoCurriculumsListQuery request, CancellationToken cancellationToken)
    {
        var items = await _unitOfWork.Repository<CoCurriculum>().GetAsync(
            includeString: "TeacherCoCurriculums.Teacher,StudentCoCurriculums.Student",
            cancellationToken: cancellationToken);

        return items.Select(MapToDto).ToList();
    }

    private static CoCurriculumDto MapToDto(CoCurriculum item)
    {
        return new CoCurriculumDto
        {
            Id = item.Id,
            Name = item.Name,
            Description = item.Description,
            IsActive = item.IsActive,
            Teachers = item.TeacherCoCurriculums.Select(t => new CoCurriculumTeacherDto
            {
                TeacherId = t.TeacherId,
                TeacherName = $"{t.Teacher.FirstName} {t.Teacher.LastName}",
                StartDate = t.StartDate,
                EndDate = t.EndDate,
                IsActive = t.IsActive
            }).ToList(),
            Students = item.StudentCoCurriculums.Select(s => new CoCurriculumStudentDto
            {
                StudentId = s.StudentId,
                StudentName = $"{s.Student.FirstName} {s.Student.LastName}",
                StartDate = s.StartDate,
                EndDate = s.EndDate,
                Status = s.Status,
                Grade = s.Grade
            }).ToList()
        };
    }
}
