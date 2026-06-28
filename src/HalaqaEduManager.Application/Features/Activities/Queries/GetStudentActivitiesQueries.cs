using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using HalaqaEduManager.Application.DTOs;
using HalaqaEduManager.Application.Interfaces;
using HalaqaEduManager.Domain.Entities;
using MediatR;

namespace HalaqaEduManager.Application.Features.Activities.Queries;

public record GetStudentActivityByIdQuery(Guid Id) : IRequest<StudentActivityDto>;

public record GetStudentActivitiesListQuery() : IRequest<List<StudentActivityDto>>;

public class GetStudentActivitiesQueryHandlers :
    IRequestHandler<GetStudentActivityByIdQuery, StudentActivityDto>,
    IRequestHandler<GetStudentActivitiesListQuery, List<StudentActivityDto>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetStudentActivitiesQueryHandlers(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<StudentActivityDto> Handle(GetStudentActivityByIdQuery request, CancellationToken cancellationToken)
    {
        var items = await _unitOfWork.Repository<StudentActivity>().GetAsync(
            predicate: a => a.Id == request.Id,
            includeString: "Participations.Student,Organizations.StudentCommittee",
            cancellationToken: cancellationToken);

        var item = items.FirstOrDefault();
        if (item == null)
        {
            throw new Exception("Activity not found.");
        }

        return MapToDto(item);
    }

    public async Task<List<StudentActivityDto>> Handle(GetStudentActivitiesListQuery request, CancellationToken cancellationToken)
    {
        var items = await _unitOfWork.Repository<StudentActivity>().GetAsync(
            includeString: "Participations.Student,Organizations.StudentCommittee",
            cancellationToken: cancellationToken);

        return items.Select(MapToDto).ToList();
    }

    private static StudentActivityDto MapToDto(StudentActivity item)
    {
        return new StudentActivityDto
        {
            Id = item.Id,
            Name = item.Name,
            Description = item.Description,
            ActivityDate = item.ActivityDate,
            Location = item.Location,
            Participations = item.Participations.Select(p => new StudentActivityParticipationDto
            {
                StudentId = p.StudentId,
                StudentName = $"{p.Student.FirstName} {p.Student.LastName}",
                ParticipationStatus = p.ParticipationStatus,
                Notes = p.Notes
            }).ToList(),
            Organizations = item.Organizations.Select(o => new StudentActivityOrganizationDto
            {
                StudentCommitteeId = o.StudentCommitteeId,
                StudentCommitteeName = o.StudentCommittee.Name,
                Role = o.Role,
                Notes = o.Notes
            }).ToList()
        };
    }
}
