using System;
using System.Threading;
using System.Threading.Tasks;
using HalaqaEduManager.Application.Exceptions;
using HalaqaEduManager.Application.Interfaces;
using HalaqaEduManager.Domain.Entities;
using MediatR;

namespace HalaqaEduManager.Application.Features.CoCurriculums.Commands;

public record DeleteCoCurriculumCommand(Guid Id) : IRequest<bool>;

public class DeleteCoCurriculumCommandHandler : IRequestHandler<DeleteCoCurriculumCommand, bool>
{
    private readonly IUnitOfWork _unitOfWork;

    public DeleteCoCurriculumCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<bool> Handle(DeleteCoCurriculumCommand request, CancellationToken cancellationToken)
    {
        var coCurriculum = await _unitOfWork.Repository<CoCurriculum>().GetByIdAsync(request.Id, cancellationToken);
        if (coCurriculum == null)
        {
            throw new NotFoundException("Co-Curriculum not found.");
        }

        _unitOfWork.Repository<CoCurriculum>().Delete(coCurriculum);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return true;
    }
}
