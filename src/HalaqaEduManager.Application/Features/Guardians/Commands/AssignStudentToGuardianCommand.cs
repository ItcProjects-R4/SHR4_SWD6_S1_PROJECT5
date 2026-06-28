using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using HalaqaEduManager.Application.Exceptions;
using HalaqaEduManager.Application.Interfaces;
using HalaqaEduManager.Domain.Entities;
using HalaqaEduManager.Domain.Enums;
using MediatR;

namespace HalaqaEduManager.Application.Features.Guardians.Commands;

public record AssignStudentToGuardianCommand(
    Guid StudentId,
    Guid GuardianId,
    RelationshipType RelationshipType,
    bool IsPrimary) : IRequest<bool>;

public class AssignStudentToGuardianCommandHandler : IRequestHandler<AssignStudentToGuardianCommand, bool>
{
    private readonly IUnitOfWork _unitOfWork;

    public AssignStudentToGuardianCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<bool> Handle(AssignStudentToGuardianCommand request, CancellationToken cancellationToken)
    {
        var student = await _unitOfWork.Repository<Student>().GetByIdAsync(request.StudentId, cancellationToken);
        if (student == null)
        {
            throw new NotFoundException("Student not found.");
        }

        var guardian = await _unitOfWork.Repository<Guardian>().GetByIdAsync(request.GuardianId, cancellationToken);
        if (guardian == null)
        {
            throw new NotFoundException("Guardian not found.");
        }

        // If this is set to primary, make all other guardians of this student non-primary
        if (request.IsPrimary)
        {
            var otherGuardians = await _unitOfWork.Repository<StudentGuardian>().GetAsync(
                predicate: sg => sg.StudentId == request.StudentId && sg.IsPrimary,
                disableTracking: false,
                cancellationToken: cancellationToken);

            foreach (var sg in otherGuardians)
            {
                sg.IsPrimary = false;
                _unitOfWork.Repository<StudentGuardian>().Update(sg);
            }
        }

        var existingLinks = await _unitOfWork.Repository<StudentGuardian>().GetAsync(
            predicate: sg => sg.StudentId == request.StudentId && sg.GuardianId == request.GuardianId,
            disableTracking: false,
            cancellationToken: cancellationToken);

        if (existingLinks.Any())
        {
            var link = existingLinks.First();
            link.RelationshipType = request.RelationshipType;
            link.IsPrimary = request.IsPrimary;
            _unitOfWork.Repository<StudentGuardian>().Update(link);
        }
        else
        {
            var link = new StudentGuardian
            {
                StudentId = request.StudentId,
                GuardianId = request.GuardianId,
                RelationshipType = request.RelationshipType,
                IsPrimary = request.IsPrimary
            };
            await _unitOfWork.Repository<StudentGuardian>().AddAsync(link, cancellationToken);
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return true;
    }
}
