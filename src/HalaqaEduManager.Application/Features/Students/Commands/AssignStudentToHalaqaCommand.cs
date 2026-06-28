using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using HalaqaEduManager.Application.Exceptions;
using HalaqaEduManager.Application.Interfaces;
using HalaqaEduManager.Domain.Entities;
using HalaqaEduManager.Domain.Enums;
using MediatR;

namespace HalaqaEduManager.Application.Features.Students.Commands;

public record AssignStudentToHalaqaCommand(
    Guid StudentId,
    Guid HalaqaId,
    DateOnly JoinDate) : IRequest<bool>;

public record RemoveStudentFromHalaqaCommand(
    Guid StudentId,
    Guid HalaqaId,
    DateOnly LeaveDate) : IRequest<bool>;

public class StudentHalaqaAssignmentHandlers :
    IRequestHandler<AssignStudentToHalaqaCommand, bool>,
    IRequestHandler<RemoveStudentFromHalaqaCommand, bool>
{
    private readonly IUnitOfWork _unitOfWork;

    public StudentHalaqaAssignmentHandlers(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<bool> Handle(AssignStudentToHalaqaCommand request, CancellationToken cancellationToken)
    {
        var student = await _unitOfWork.Repository<Student>().GetByIdAsync(request.StudentId, cancellationToken);
        if (student == null)
        {
            throw new NotFoundException("Student not found.");
        }

        var halaqa = await _unitOfWork.Repository<Halaqa>().GetByIdAsync(request.HalaqaId, cancellationToken);
        if (halaqa == null)
        {
            throw new NotFoundException("Halaqa not found.");
        }

        // Deactivate existing current assignments
        var activeAssignments = await _unitOfWork.Repository<StudentHalaqa>().GetAsync(
            predicate: sh => sh.StudentId == request.StudentId && sh.IsCurrent,
            disableTracking: false,
            cancellationToken: cancellationToken);

        foreach (var active in activeAssignments)
        {
            active.IsCurrent = false;
            active.LeaveDate = request.JoinDate;
            _unitOfWork.Repository<StudentHalaqa>().Update(active);
        }

        // Check if there is an inactive assignment for this specific Halaqa that we can reactivate or create a new one
        var newAssignment = new StudentHalaqa
        {
            StudentId = request.StudentId,
            HalaqaId = request.HalaqaId,
            JoinDate = request.JoinDate,
            IsCurrent = true
        };

        student.IsActive = true;
        _unitOfWork.Repository<Student>().Update(student);

        await _unitOfWork.Repository<StudentHalaqa>().AddAsync(newAssignment, cancellationToken);

        // ─── إشعار للطالب عند إضافته للحلقة ───────────────────────────────
        if (student.UserId.HasValue)
        {
            var notification = new Notification
            {
                UserId  = student.UserId.Value,
                Title   = "تم تسجيلك في حلقة قرآنية",
                Message = $"تم إضافتك إلى حلقة \"{halaqa.Name}\" بتاريخ {request.JoinDate:yyyy/MM/dd}. أهلاً بك! 📖",
                Type    = NotificationType.General,
                IsRead  = false
            };
            await _unitOfWork.Repository<Notification>().AddAsync(notification, cancellationToken);
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> Handle(RemoveStudentFromHalaqaCommand request, CancellationToken cancellationToken)
    {
        var activeAssignments = await _unitOfWork.Repository<StudentHalaqa>().GetAsync(
            predicate: sh => sh.StudentId == request.StudentId && sh.HalaqaId == request.HalaqaId && sh.IsCurrent,
            disableTracking: false,
            cancellationToken: cancellationToken);

        var active = activeAssignments.FirstOrDefault();
        if (active == null)
        {
            throw new NotFoundException("Active student assignment to this Halaqa not found.");
        }

        active.IsCurrent = false;
        active.LeaveDate = request.LeaveDate;

        _unitOfWork.Repository<StudentHalaqa>().Update(active);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return true;
    }
}
