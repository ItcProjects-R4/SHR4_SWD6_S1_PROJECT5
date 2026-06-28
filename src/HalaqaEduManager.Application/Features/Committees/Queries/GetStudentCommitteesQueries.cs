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

namespace HalaqaEduManager.Application.Features.Committees.Queries;

public record GetStudentCommitteeByIdQuery(Guid Id) : IRequest<StudentCommitteeDto>;

public record GetStudentCommitteesListQuery() : IRequest<List<StudentCommitteeDto>>;

public class GetStudentCommitteesQueryHandlers :
    IRequestHandler<GetStudentCommitteeByIdQuery, StudentCommitteeDto>,
    IRequestHandler<GetStudentCommitteesListQuery, List<StudentCommitteeDto>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetStudentCommitteesQueryHandlers(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<StudentCommitteeDto> Handle(GetStudentCommitteeByIdQuery request, CancellationToken cancellationToken)
    {
        var items = await _unitOfWork.Repository<StudentCommittee>().GetAsync(
            predicate: c => c.Id == request.Id,
            includeString: "Memberships.Student,Managers.Student",
            cancellationToken: cancellationToken);

        var item = items.FirstOrDefault();
        if (item == null)
        {
            throw new NotFoundException("Committee not found.");
        }

        return MapToDto(item);
    }

    public async Task<List<StudentCommitteeDto>> Handle(GetStudentCommitteesListQuery request, CancellationToken cancellationToken)
    {
        var items = await _unitOfWork.Repository<StudentCommittee>().GetAsync(
            includeString: "Memberships.Student,Managers.Student",
            cancellationToken: cancellationToken);

        return items.Select(MapToDto).ToList();
    }

    private static StudentCommitteeDto MapToDto(StudentCommittee item)
    {
        return new StudentCommitteeDto
        {
            Id = item.Id,
            Name = item.Name,
            Description = item.Description,
            IsActive = item.IsActive,
            Members = item.Memberships.Select(m => new StudentCommitteeMembershipDto
            {
                StudentId = m.StudentId,
                StudentName = $"{m.Student.FirstName} {m.Student.LastName}",
                JoinDate = m.JoinDate,
                LeaveDate = m.LeaveDate,
                IsCurrent = m.IsCurrent
            }).ToList(),
            Managers = item.Managers.Select(mg => new StudentCommitteeManagerDto
            {
                StudentId = mg.StudentId,
                StudentName = $"{mg.Student.FirstName} {mg.Student.LastName}",
                StartDate = mg.StartDate,
                EndDate = mg.EndDate,
                IsCurrent = mg.IsCurrent
            }).ToList()
        };
    }
}
