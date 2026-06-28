using System;
using System.Threading;
using System.Threading.Tasks;
using HalaqaEduManager.Application.Exceptions;
using HalaqaEduManager.Application.Interfaces;
using HalaqaEduManager.Domain.Entities;
using MediatR;

namespace HalaqaEduManager.Application.Features.Activities.Commands;

public record DeleteStudentActivityCommand(Guid Id) : IRequest<bool>;

public class DeleteStudentActivityCommandHandler : IRequestHandler<DeleteStudentActivityCommand, bool>
{
    private readonly IUnitOfWork _unitOfWork;

    public DeleteStudentActivityCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<bool> Handle(DeleteStudentActivityCommand request, CancellationToken cancellationToken)
    {
        var activity = await _unitOfWork.Repository<StudentActivity>().GetByIdAsync(request.Id, cancellationToken);
        if (activity == null)
        {
            throw new NotFoundException("Activity not found.");
        }

        _unitOfWork.Repository<StudentActivity>().Delete(activity);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return true;
    }
}
