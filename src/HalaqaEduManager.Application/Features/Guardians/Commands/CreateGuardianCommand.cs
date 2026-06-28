using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using HalaqaEduManager.Application.DTOs;
using HalaqaEduManager.Application.Exceptions;
using HalaqaEduManager.Application.Interfaces;
using HalaqaEduManager.Domain.Entities;
using MediatR;

namespace HalaqaEduManager.Application.Features.Guardians.Commands;

public record CreateGuardianCommand(
    Guid? UserId,
    string FirstName,
    string LastName,
    DateOnly DateOfBirth,
    List<string> PhoneNumbers) : IRequest<GuardianDto>;

public class CreateGuardianCommandHandler : IRequestHandler<CreateGuardianCommand, GuardianDto>
{
    private readonly IUnitOfWork _unitOfWork;

    public CreateGuardianCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<GuardianDto> Handle(CreateGuardianCommand request, CancellationToken cancellationToken)
    {
        if (request.UserId.HasValue)
        {
            var user = await _unitOfWork.Repository<ApplicationUser>().GetByIdAsync(request.UserId.Value, cancellationToken);
            if (user == null)
            {
                throw new NotFoundException("Linked user not found.");
            }

            var existingGuardians = await _unitOfWork.Repository<Guardian>().GetAsync(g => g.UserId == request.UserId.Value, cancellationToken: cancellationToken);
            if (existingGuardians.Any())
            {
                throw new BadRequestException("A guardian profile already exists for this user.");
            }
        }

        var guardian = new Guardian
        {
            UserId = request.UserId,
            FirstName = request.FirstName,
            LastName = request.LastName,
            DateOfBirth = request.DateOfBirth,
            IsActive = true
        };

        if (request.PhoneNumbers != null)
        {
            foreach (var phone in request.PhoneNumbers)
            {
                guardian.PhoneNumbers.Add(new GuardianPhoneNumber
                {
                    PhoneNumber = phone,
                    IsPrimary = guardian.PhoneNumbers.Count == 0
                });
            }
        }

        await _unitOfWork.Repository<Guardian>().AddAsync(guardian, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new GuardianDto
        {
            Id = guardian.Id,
            UserId = guardian.UserId,
            FirstName = guardian.FirstName,
            LastName = guardian.LastName,
            DateOfBirth = guardian.DateOfBirth,
            IsActive = guardian.IsActive,
            PhoneNumbers = guardian.PhoneNumbers.Select(p => p.PhoneNumber).ToList()
        };
    }
}
