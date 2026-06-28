using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using HalaqaEduManager.Application.Exceptions;
using HalaqaEduManager.Application.Interfaces;
using HalaqaEduManager.Domain.Entities;
using HalaqaEduManager.Domain.Enums;
using MediatR;

namespace HalaqaEduManager.Application.Features.Halaqas.Commands;

public record AssignTeacherToHalaqaCommand(
    Guid HalaqaId,
    Guid TeacherId,
    HalaqaTeacherRole Role,
    DateOnly StartDate) : IRequest<bool>;

public record RemoveTeacherFromHalaqaCommand(
    Guid HalaqaId,
    Guid TeacherId,
    DateOnly LeaveDate) : IRequest<bool>;

public class HalaqaTeacherAssignmentHandlers :
    IRequestHandler<AssignTeacherToHalaqaCommand, bool>,
    IRequestHandler<RemoveTeacherFromHalaqaCommand, bool>
{
    private readonly IUnitOfWork _unitOfWork;

    public HalaqaTeacherAssignmentHandlers(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<bool> Handle(AssignTeacherToHalaqaCommand request, CancellationToken cancellationToken)
    {
        var halaqa = await _unitOfWork.Repository<Halaqa>().GetByIdAsync(request.HalaqaId, cancellationToken);
        if (halaqa == null)
        {
            throw new NotFoundException("Halaqa not found.");
        }

        var teacher = await _unitOfWork.Repository<Teacher>().GetByIdAsync(request.TeacherId, cancellationToken);
        if (teacher == null)
        {
            throw new NotFoundException("Teacher not found.");
        }

        var existingAssignments = await _unitOfWork.Repository<HalaqaTeacher>().GetAsync(
            predicate: ht => ht.HalaqaId == request.HalaqaId && ht.TeacherId == request.TeacherId && ht.IsActive,
            disableTracking: false,
            cancellationToken: cancellationToken);

        if (existingAssignments.Any())
        {
            var assignment = existingAssignments.First();
            assignment.Role = request.Role;
            assignment.StartDate = request.StartDate;
            _unitOfWork.Repository<HalaqaTeacher>().Update(assignment);
        }
        else
        {
            var assignment = new HalaqaTeacher
            {
                HalaqaId = request.HalaqaId,
                TeacherId = request.TeacherId,
                Role = request.Role,
                StartDate = request.StartDate,
                IsActive = true
            };
            await _unitOfWork.Repository<HalaqaTeacher>().AddAsync(assignment, cancellationToken);
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        // ─── إشعار للمعلم عند تعيينه للحلقة ──────────────────────────────
        if (teacher.UserId.HasValue)
        {
            var roleAr = request.Role switch
            {
                HalaqaTeacherRole.MainTeacher      => "معلم أساسي",
                HalaqaTeacherRole.AssistantTeacher => "معلم مساعد",
                HalaqaTeacherRole.Supervisor       => "مشرف",
                _                                  => request.Role.ToString()
            };
            var notification = new Notification
            {
                UserId  = teacher.UserId.Value,
                Title   = "تم تعيينك في حلقة قرآنية",
                Message = $"تم تعيينك في حلقة \"{halaqa.Name}\" بدور {roleAr} اعتبارًا من تاريخ {request.StartDate:yyyy/MM/dd}. بارك الله فيك! 🎓",
                Type    = NotificationType.General,
                IsRead  = false
            };
            await _unitOfWork.Repository<Notification>().AddAsync(notification, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }

        return true;
    }

    public async Task<bool> Handle(RemoveTeacherFromHalaqaCommand request, CancellationToken cancellationToken)
    {
        var assignments = await _unitOfWork.Repository<HalaqaTeacher>().GetAsync(
            predicate: ht => ht.HalaqaId == request.HalaqaId && ht.TeacherId == request.TeacherId && ht.IsActive,
            disableTracking: false,
            cancellationToken: cancellationToken);

        var assignment = assignments.FirstOrDefault();
        if (assignment == null)
        {
            throw new NotFoundException("Active teacher assignment for this Halaqa not found.");
        }

        assignment.IsActive = false;
        assignment.EndDate = request.LeaveDate;

        _unitOfWork.Repository<HalaqaTeacher>().Update(assignment);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return true;
    }
}
