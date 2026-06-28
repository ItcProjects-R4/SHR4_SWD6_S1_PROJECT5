using System;
using System.Threading;
using System.Threading.Tasks;
using HalaqaEduManager.Application.DTOs;
using HalaqaEduManager.Application.Exceptions;
using HalaqaEduManager.Application.Interfaces;
using HalaqaEduManager.Domain.Entities;
using MediatR;

namespace HalaqaEduManager.Application.Features.Activities.Commands;

public record UpdateStudentActivityCommand(
    Guid Id,
    string Name,
    string Description,
    DateTime ActivityDate,
    string? Location) : IRequest<StudentActivityDto>;

public class UpdateStudentActivityCommandHandler : IRequestHandler<UpdateStudentActivityCommand, StudentActivityDto>
{
    private readonly IUnitOfWork _unitOfWork;

    public UpdateStudentActivityCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<StudentActivityDto> Handle(UpdateStudentActivityCommand request, CancellationToken cancellationToken)
    {
        var activity = await _unitOfWork.Repository<StudentActivity>().GetByIdAsync(request.Id, cancellationToken);
        if (activity == null)
        {
            throw new NotFoundException("Activity not found.");
        }

        activity.Name = request.Name;
        activity.Description = request.Description;
        activity.ActivityDate = request.ActivityDate;
        activity.Location = request.Location;

        _unitOfWork.Repository<StudentActivity>().Update(activity);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new StudentActivityDto
        {
            Id = activity.Id,
            Name = activity.Name,
            Description = activity.Description,
            ActivityDate = activity.ActivityDate,
            Location = activity.Location
        };
    }
}
