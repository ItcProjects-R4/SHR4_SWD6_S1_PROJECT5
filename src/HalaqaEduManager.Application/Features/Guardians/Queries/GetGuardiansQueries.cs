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

namespace HalaqaEduManager.Application.Features.Guardians.Queries;

public record GetGuardianByIdQuery(Guid Id) : IRequest<GuardianDto>;

public record GetGuardiansListQuery() : IRequest<List<GuardianDto>>;

public class GetGuardiansQueryHandlers :
    IRequestHandler<GetGuardianByIdQuery, GuardianDto>,
    IRequestHandler<GetGuardiansListQuery, List<GuardianDto>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetGuardiansQueryHandlers(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<GuardianDto> Handle(GetGuardianByIdQuery request, CancellationToken cancellationToken)
    {
        var guardians = await _unitOfWork.Repository<Guardian>().GetAsync(
            predicate: g => g.Id == request.Id,
            includeString: "PhoneNumbers,StudentGuardians.Student",
            cancellationToken: cancellationToken);

        var guardian = guardians.FirstOrDefault();
        if (guardian == null)
        {
            throw new NotFoundException("Guardian not found.");
        }

        return MapToDto(guardian);
    }

    public async Task<List<GuardianDto>> Handle(GetGuardiansListQuery request, CancellationToken cancellationToken)
    {
        var guardians = await _unitOfWork.Repository<Guardian>().GetAsync(
            includeString: "PhoneNumbers,StudentGuardians.Student",
            cancellationToken: cancellationToken);

        return guardians.Select(MapToDto).ToList();
    }

    private static GuardianDto MapToDto(Guardian guardian)
    {
        return new GuardianDto
        {
            Id = guardian.Id,
            UserId = guardian.UserId,
            FirstName = guardian.FirstName,
            LastName = guardian.LastName,
            DateOfBirth = guardian.DateOfBirth,
            IsActive = guardian.IsActive,
            PhoneNumbers = guardian.PhoneNumbers.Select(p => p.PhoneNumber).ToList(),
            Students = guardian.StudentGuardians.Select(sg => new GuardianStudentDto
            {
                StudentId = sg.StudentId,
                StudentName = $"{sg.Student.FirstName} {sg.Student.LastName}",
                RelationshipType = sg.RelationshipType,
                IsPrimary = sg.IsPrimary
            }).ToList()
        };
    }
}
