using System;
using System.Threading;
using System.Threading.Tasks;
using HalaqaEduManager.Application.Exceptions;
using HalaqaEduManager.Application.Interfaces;
using HalaqaEduManager.Domain.Entities;
using MediatR;

namespace HalaqaEduManager.Application.Features.Students.Commands;

public record DeleteStudentCommand(Guid Id) : IRequest<bool>;

public class DeleteStudentCommandHandler : IRequestHandler<DeleteStudentCommand, bool>
{
    private readonly IUnitOfWork _unitOfWork;

    public DeleteStudentCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<bool> Handle(DeleteStudentCommand request, CancellationToken cancellationToken)
    {
        var student = await _unitOfWork.Repository<Student>().GetByIdAsync(request.Id, cancellationToken);
        if (student == null)
        {
            throw new NotFoundException("Student not found.");
        }

        _unitOfWork.Repository<Student>().Delete(student);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return true;
    }
}
