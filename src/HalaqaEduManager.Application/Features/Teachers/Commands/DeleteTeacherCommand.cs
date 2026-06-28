using System;
using System.Threading;
using System.Threading.Tasks;
using HalaqaEduManager.Application.Exceptions;
using HalaqaEduManager.Application.Interfaces;
using HalaqaEduManager.Domain.Entities;
using MediatR;

namespace HalaqaEduManager.Application.Features.Teachers.Commands;

public record DeleteTeacherCommand(Guid Id) : IRequest<bool>;

public class DeleteTeacherCommandHandler : IRequestHandler<DeleteTeacherCommand, bool>
{
    private readonly IUnitOfWork _unitOfWork;

    public DeleteTeacherCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<bool> Handle(DeleteTeacherCommand request, CancellationToken cancellationToken)
    {
        var teacher = await _unitOfWork.Repository<Teacher>().GetByIdAsync(request.Id, cancellationToken);
        if (teacher == null)
        {
            throw new NotFoundException("Teacher not found.");
        }

        _unitOfWork.Repository<Teacher>().Delete(teacher);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return true;
    }
}
