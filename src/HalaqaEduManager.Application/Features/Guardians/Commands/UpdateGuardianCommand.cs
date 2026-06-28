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

public record UpdateGuardianCommand(
    Guid Id,
    Guid? UserId,
    string FirstName,
    string LastName,
    DateOnly DateOfBirth,
    bool IsActive,
    List<string> PhoneNumbers) : IRequest<GuardianDto>;

public class UpdateGuardianCommandHandler : IRequestHandler<UpdateGuardianCommand, GuardianDto>
{
    private readonly IUnitOfWork _unitOfWork;

    public UpdateGuardianCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<GuardianDto> Handle(UpdateGuardianCommand request, CancellationToken cancellationToken)
    {
        var guardians = await _unitOfWork.Repository<Guardian>().GetAsync(
            predicate: g => g.Id == request.Id,
            includeString: "PhoneNumbers",
            disableTracking: false,
            cancellationToken: cancellationToken);

        var guardian = guardians.FirstOrDefault();
        if (guardian == null)
        {
            throw new NotFoundException("Guardian not found.");
        }

        if (request.UserId.HasValue && request.UserId != guardian.UserId)
        {
            var user = await _unitOfWork.Repository<ApplicationUser>().GetByIdAsync(request.UserId.Value, cancellationToken);
            if (user == null)
            {
                throw new NotFoundException("Linked user not found.");
            }

            var existingGuardians = await _unitOfWork.Repository<Guardian>().GetAsync(g => g.UserId == request.UserId.Value && g.Id != guardian.Id, cancellationToken: cancellationToken);
            if (existingGuardians.Any())
            {
                throw new BadRequestException("A guardian profile already exists for this user.");
            }
        }

        guardian.UserId = request.UserId;
        guardian.FirstName = request.FirstName;
        guardian.LastName = request.LastName;
        guardian.DateOfBirth = request.DateOfBirth;
        guardian.IsActive = request.IsActive;

        // Update Phone Numbers
        foreach (var existingPhone in guardian.PhoneNumbers.ToList())
        {
            _unitOfWork.Repository<GuardianPhoneNumber>().Delete(existingPhone);
        }
        guardian.PhoneNumbers.Clear();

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

        _unitOfWork.Repository<Guardian>().Update(guardian);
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
