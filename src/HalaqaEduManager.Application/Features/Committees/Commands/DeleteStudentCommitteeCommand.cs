using System;
using System.Threading;
using System.Threading.Tasks;
using HalaqaEduManager.Application.Exceptions;
using HalaqaEduManager.Application.Interfaces;
using HalaqaEduManager.Domain.Entities;
using MediatR;

namespace HalaqaEduManager.Application.Features.Committees.Commands;

public record DeleteStudentCommitteeCommand(Guid Id) : IRequest<bool>;

public class DeleteStudentCommitteeCommandHandler : IRequestHandler<DeleteStudentCommitteeCommand, bool>
{
    private readonly IUnitOfWork _unitOfWork;

    public DeleteStudentCommitteeCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<bool> Handle(DeleteStudentCommitteeCommand request, CancellationToken cancellationToken)
    {
        var committee = await _unitOfWork.Repository<StudentCommittee>().GetByIdAsync(request.Id, cancellationToken);
        if (committee == null)
        {
            throw new NotFoundException("Committee not found.");
        }

        _unitOfWork.Repository<StudentCommittee>().Delete(committee);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return true;
    }
}
