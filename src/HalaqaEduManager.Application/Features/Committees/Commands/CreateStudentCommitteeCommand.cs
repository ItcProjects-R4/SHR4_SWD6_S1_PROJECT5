using System;
using System.Threading;
using System.Threading.Tasks;
using HalaqaEduManager.Application.DTOs;
using HalaqaEduManager.Application.Exceptions;
using HalaqaEduManager.Application.Interfaces;
using HalaqaEduManager.Domain.Entities;
using MediatR;

namespace HalaqaEduManager.Application.Features.Committees.Commands;

public record CreateStudentCommitteeCommand(string Name, string? Description) : IRequest<StudentCommitteeDto>;

public class CreateStudentCommitteeCommandHandler : IRequestHandler<CreateStudentCommitteeCommand, StudentCommitteeDto>
{
    private readonly IUnitOfWork _unitOfWork;

    public CreateStudentCommitteeCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<StudentCommitteeDto> Handle(CreateStudentCommitteeCommand request, CancellationToken cancellationToken)
    {
        var existing = await _unitOfWork.Repository<StudentCommittee>().GetAsync(c => c.Name == request.Name, cancellationToken: cancellationToken);
        if (existing.Any())
        {
            throw new BadRequestException($"Committee with the name '{request.Name}' already exists.");
        }

        var committee = new StudentCommittee
        {
            Name = request.Name,
            Description = request.Description,
            IsActive = true
        };

        await _unitOfWork.Repository<StudentCommittee>().AddAsync(committee, cancellationToken);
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
