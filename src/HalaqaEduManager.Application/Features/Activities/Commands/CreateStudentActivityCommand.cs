using System;
using System.Threading;
using System.Threading.Tasks;
using HalaqaEduManager.Application.DTOs;
using HalaqaEduManager.Application.Interfaces;
using HalaqaEduManager.Domain.Entities;
using MediatR;

namespace HalaqaEduManager.Application.Features.Activities.Commands;

public record CreateStudentActivityCommand(
    string Name,
    string Description,
    DateTime ActivityDate,
    string? Location) : IRequest<StudentActivityDto>;

public class CreateStudentActivityCommandHandler : IRequestHandler<CreateStudentActivityCommand, StudentActivityDto>
{
    private readonly IUnitOfWork _unitOfWork;

    public CreateStudentActivityCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<StudentActivityDto> Handle(CreateStudentActivityCommand request, CancellationToken cancellationToken)
    {
        var activity = new StudentActivity
        {
            Name = request.Name,
            Description = request.Description,
            ActivityDate = request.ActivityDate,
            Location = request.Location
        };

        await _unitOfWork.Repository<StudentActivity>().AddAsync(activity, cancellationToken);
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
