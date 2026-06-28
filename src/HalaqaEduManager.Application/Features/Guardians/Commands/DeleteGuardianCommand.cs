using System;
using System.Threading;
using System.Threading.Tasks;
using HalaqaEduManager.Application.Exceptions;
using HalaqaEduManager.Application.Interfaces;
using HalaqaEduManager.Domain.Entities;
using MediatR;

namespace HalaqaEduManager.Application.Features.Guardians.Commands;

public record DeleteGuardianCommand(Guid Id) : IRequest<bool>;

public class DeleteGuardianCommandHandler : IRequestHandler<DeleteGuardianCommand, bool>
{
    private readonly IUnitOfWork _unitOfWork;

    public DeleteGuardianCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<bool> Handle(DeleteGuardianCommand request, CancellationToken cancellationToken)
    {
        var guardian = await _unitOfWork.Repository<Guardian>().GetByIdAsync(request.Id, cancellationToken);
        if (guardian == null)
        {
            throw new NotFoundException("Guardian not found.");
        }

        _unitOfWork.Repository<Guardian>().Delete(guardian);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return true;
    }
}
