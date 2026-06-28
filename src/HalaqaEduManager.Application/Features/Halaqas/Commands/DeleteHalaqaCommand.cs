using System;
using System.Threading;
using System.Threading.Tasks;
using HalaqaEduManager.Application.Exceptions;
using HalaqaEduManager.Application.Interfaces;
using HalaqaEduManager.Domain.Entities;
using MediatR;

namespace HalaqaEduManager.Application.Features.Halaqas.Commands;

public record DeleteHalaqaCommand(Guid Id) : IRequest<bool>;

public class DeleteHalaqaCommandHandler : IRequestHandler<DeleteHalaqaCommand, bool>
{
    private readonly IUnitOfWork _unitOfWork;

    public DeleteHalaqaCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<bool> Handle(DeleteHalaqaCommand request, CancellationToken cancellationToken)
    {
        var halaqa = await _unitOfWork.Repository<Halaqa>().GetByIdAsync(request.Id, cancellationToken);
        if (halaqa == null)
        {
            throw new NotFoundException("Halaqa not found.");
        }

        _unitOfWork.Repository<Halaqa>().Delete(halaqa);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return true;
    }
}
