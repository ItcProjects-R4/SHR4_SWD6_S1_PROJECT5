using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using HalaqaEduManager.Application.Exceptions;
using HalaqaEduManager.Application.Interfaces;
using HalaqaEduManager.Domain.Entities;
using HalaqaEduManager.Domain.Enums;
using MediatR;

namespace HalaqaEduManager.Application.Features.Activities.Commands;

public record RecordActivityParticipationCommand(
    Guid StudentActivityId,
    Guid StudentId,
    ActivityParticipationStatus ParticipationStatus,
    string? Notes) : IRequest<bool>;

public record AssignCommitteeToActivityCommand(
    Guid StudentActivityId,
    Guid StudentCommitteeId,
    string? Role,
    string? Notes) : IRequest<bool>;

public class ActivityParticipationHandlers :
    IRequestHandler<RecordActivityParticipationCommand, bool>,
    IRequestHandler<AssignCommitteeToActivityCommand, bool>
{
    private readonly IUnitOfWork _unitOfWork;

    public ActivityParticipationHandlers(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<bool> Handle(RecordActivityParticipationCommand request, CancellationToken cancellationToken)
    {
        var activity = await _unitOfWork.Repository<StudentActivity>().GetByIdAsync(request.StudentActivityId, cancellationToken);
        if (activity == null) throw new NotFoundException("Activity not found.");

        var student = await _unitOfWork.Repository<Student>().GetByIdAsync(request.StudentId, cancellationToken);
        if (student == null) throw new NotFoundException("Student not found.");

        var existing = await _unitOfWork.Repository<StudentActivityParticipation>().GetAsync(
            predicate: p => p.StudentActivityId == request.StudentActivityId && p.StudentId == request.StudentId,
            disableTracking: false,
            cancellationToken: cancellationToken);

        if (existing.Any())
        {
            var participation = existing.First();
            participation.ParticipationStatus = request.ParticipationStatus;
            participation.Notes = request.Notes;
            _unitOfWork.Repository<StudentActivityParticipation>().Update(participation);
        }
        else
        {
            var participation = new StudentActivityParticipation
            {
                StudentActivityId = request.StudentActivityId,
                StudentId = request.StudentId,
                ParticipationStatus = request.ParticipationStatus,
                Notes = request.Notes
            };
            await _unitOfWork.Repository<StudentActivityParticipation>().AddAsync(participation, cancellationToken);
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> Handle(AssignCommitteeToActivityCommand request, CancellationToken cancellationToken)
    {
        var activity = await _unitOfWork.Repository<StudentActivity>().GetByIdAsync(request.StudentActivityId, cancellationToken);
        if (activity == null) throw new NotFoundException("Activity not found.");

        var committee = await _unitOfWork.Repository<StudentCommittee>().GetByIdAsync(request.StudentCommitteeId, cancellationToken);
        if (committee == null) throw new NotFoundException("Committee not found.");

        var existing = await _unitOfWork.Repository<StudentActivityOrganization>().GetAsync(
            predicate: o => o.StudentActivityId == request.StudentActivityId && o.StudentCommitteeId == request.StudentCommitteeId,
            disableTracking: false,
            cancellationToken: cancellationToken);

        if (existing.Any())
        {
            var organization = existing.First();
            organization.Role = request.Role;
            organization.Notes = request.Notes;
            _unitOfWork.Repository<StudentActivityOrganization>().Update(organization);
        }
        else
        {
            var organization = new StudentActivityOrganization
            {
                StudentActivityId = request.StudentActivityId,
                StudentCommitteeId = request.StudentCommitteeId,
                Role = request.Role,
                Notes = request.Notes
            };
            await _unitOfWork.Repository<StudentActivityOrganization>().AddAsync(organization, cancellationToken);
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return true;
    }
}
