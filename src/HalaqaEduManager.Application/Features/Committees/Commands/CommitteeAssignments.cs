using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using HalaqaEduManager.Application.Exceptions;
using HalaqaEduManager.Application.Interfaces;
using HalaqaEduManager.Domain.Entities;
using MediatR;

namespace HalaqaEduManager.Application.Features.Committees.Commands;

public record AssignStudentToCommitteeCommand(
    Guid StudentCommitteeId,
    Guid StudentId,
    DateOnly JoinDate) : IRequest<bool>;

public record RemoveStudentFromCommitteeCommand(
    Guid StudentCommitteeId,
    Guid StudentId,
    DateOnly LeaveDate) : IRequest<bool>;

public record AssignCommitteeManagerCommand(
    Guid StudentCommitteeId,
    Guid StudentId,
    DateOnly StartDate) : IRequest<bool>;

public record RemoveCommitteeManagerCommand(
    Guid StudentCommitteeId,
    Guid StudentId,
    DateOnly EndDate) : IRequest<bool>;

public class CommitteeAssignmentHandlers :
    IRequestHandler<AssignStudentToCommitteeCommand, bool>,
    IRequestHandler<RemoveStudentFromCommitteeCommand, bool>,
    IRequestHandler<AssignCommitteeManagerCommand, bool>,
    IRequestHandler<RemoveCommitteeManagerCommand, bool>
{
    private readonly IUnitOfWork _unitOfWork;

    public CommitteeAssignmentHandlers(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<bool> Handle(AssignStudentToCommitteeCommand request, CancellationToken cancellationToken)
    {
        var committee = await _unitOfWork.Repository<StudentCommittee>().GetByIdAsync(request.StudentCommitteeId, cancellationToken);
        if (committee == null) throw new NotFoundException("Committee not found.");

        var student = await _unitOfWork.Repository<Student>().GetByIdAsync(request.StudentId, cancellationToken);
        if (student == null) throw new NotFoundException("Student not found.");

        var existing = await _unitOfWork.Repository<StudentCommitteeMembership>().GetAsync(
            predicate: m => m.StudentCommitteeId == request.StudentCommitteeId && m.StudentId == request.StudentId && m.IsCurrent,
            disableTracking: false,
            cancellationToken: cancellationToken);

        if (existing.Any())
        {
            throw new BadRequestException("Student is already an active member of this committee.");
        }

        var membership = new StudentCommitteeMembership
        {
            StudentCommitteeId = request.StudentCommitteeId,
            StudentId = request.StudentId,
            JoinDate = request.JoinDate,
            IsCurrent = true
        };

        await _unitOfWork.Repository<StudentCommitteeMembership>().AddAsync(membership, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> Handle(RemoveStudentFromCommitteeCommand request, CancellationToken cancellationToken)
    {
        var existing = await _unitOfWork.Repository<StudentCommitteeMembership>().GetAsync(
            predicate: m => m.StudentCommitteeId == request.StudentCommitteeId && m.StudentId == request.StudentId && m.IsCurrent,
            disableTracking: false,
            cancellationToken: cancellationToken);

        var membership = existing.FirstOrDefault();
        if (membership == null) throw new NotFoundException("Active membership not found.");

        membership.IsCurrent = false;
        membership.LeaveDate = request.LeaveDate;

        _unitOfWork.Repository<StudentCommitteeMembership>().Update(membership);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> Handle(AssignCommitteeManagerCommand request, CancellationToken cancellationToken)
    {
        var committee = await _unitOfWork.Repository<StudentCommittee>().GetByIdAsync(request.StudentCommitteeId, cancellationToken);
        if (committee == null) throw new NotFoundException("Committee not found.");

        var student = await _unitOfWork.Repository<Student>().GetByIdAsync(request.StudentId, cancellationToken);
        if (student == null) throw new NotFoundException("Student not found.");

        // Deactivate existing managers
        var activeManagers = await _unitOfWork.Repository<StudentCommitteeManager>().GetAsync(
            predicate: m => m.StudentCommitteeId == request.StudentCommitteeId && m.IsCurrent,
            disableTracking: false,
            cancellationToken: cancellationToken);

        foreach (var manager in activeManagers)
        {
            manager.IsCurrent = false;
            manager.EndDate = request.StartDate;
            _unitOfWork.Repository<StudentCommitteeManager>().Update(manager);
        }

        var newManager = new StudentCommitteeManager
        {
            StudentCommitteeId = request.StudentCommitteeId,
            StudentId = request.StudentId,
            StartDate = request.StartDate,
            IsCurrent = true
        };

        await _unitOfWork.Repository<StudentCommitteeManager>().AddAsync(newManager, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> Handle(RemoveCommitteeManagerCommand request, CancellationToken cancellationToken)
    {
        var existing = await _unitOfWork.Repository<StudentCommitteeManager>().GetAsync(
            predicate: m => m.StudentCommitteeId == request.StudentCommitteeId && m.StudentId == request.StudentId && m.IsCurrent,
            disableTracking: false,
            cancellationToken: cancellationToken);

        var manager = existing.FirstOrDefault();
        if (manager == null) throw new NotFoundException("Active manager assignment not found.");

        manager.IsCurrent = false;
        manager.EndDate = request.EndDate;

        _unitOfWork.Repository<StudentCommitteeManager>().Update(manager);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return true;
    }
}
