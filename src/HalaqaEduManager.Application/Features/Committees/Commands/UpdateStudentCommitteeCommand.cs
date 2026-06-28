using System;
using System.Threading;
using System.Threading.Tasks;
using HalaqaEduManager.Application.DTOs;
using HalaqaEduManager.Application.Exceptions;
using HalaqaEduManager.Application.Interfaces;
using HalaqaEduManager.Domain.Entities;
using MediatR;

namespace HalaqaEduManager.Application.Features.Committees.Commands;

public record UpdateStudentCommitteeCommand(Guid Id, string Name, string? Description, bool IsActive) : IRequest<StudentCommitteeDto>;

public class UpdateStudentCommitteeCommandHandler : IRequestHandler<UpdateStudentCommitteeCommand, StudentCommitteeDto>
{
    private readonly IUnitOfWork _unitOfWork;

    public UpdateStudentCommitteeCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<StudentCommitteeDto> Handle(UpdateStudentCommitteeCommand request, CancellationToken cancellationToken)
    {
        var committee = await _unitOfWork.Repository<StudentCommittee>().GetByIdAsync(request.Id, cancellationToken);
        if (committee == null)
        {
            throw new NotFoundException("Committee not found.");
        }

        var existing = await _unitOfWork.Repository<StudentCommittee>().GetAsync(c => c.Name == request.Name && c.Id != request.Id, cancellationToken: cancellationToken);
        if (existing.Any())
        {
            throw new BadRequestException($"Committee with the name '{request.Name}' already exists.");
        }

        committee.Name = request.Name;
        committee.Description = request.Description;
        committee.IsActive = request.IsActive;

        _unitOfWork.Repository<StudentCommittee>().Update(committee);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new StudentCommitteeDto
        {
            Id = committee.Id,
            Name = committee.Name,
            Description = committee.Description,
            IsActive = committee.IsActive
        };
    }
}
