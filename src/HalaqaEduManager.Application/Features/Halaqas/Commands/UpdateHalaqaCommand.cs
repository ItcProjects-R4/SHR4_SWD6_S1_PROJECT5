using System;
using System.Threading;
using System.Threading.Tasks;
using HalaqaEduManager.Application.DTOs;
using HalaqaEduManager.Application.Exceptions;
using HalaqaEduManager.Application.Interfaces;
using HalaqaEduManager.Domain.Entities;
using HalaqaEduManager.Domain.Enums;
using MediatR;

namespace HalaqaEduManager.Application.Features.Halaqas.Commands;

public record UpdateHalaqaCommand(
    Guid Id,
    string Name,
    string? Description,
    GenderType GenderType,
    int? Capacity,
    bool IsActive) : IRequest<HalaqaDto>;

public class UpdateHalaqaCommandHandler : IRequestHandler<UpdateHalaqaCommand, HalaqaDto>
{
    private readonly IUnitOfWork _unitOfWork;

    public UpdateHalaqaCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<HalaqaDto> Handle(UpdateHalaqaCommand request, CancellationToken cancellationToken)
    {
        var halaqa = await _unitOfWork.Repository<Halaqa>().GetByIdAsync(request.Id, cancellationToken);
        if (halaqa == null)
        {
            throw new NotFoundException("Halaqa not found.");
        }

        var duplicateHalaqas = await _unitOfWork.Repository<Halaqa>().GetAsync(h => h.Name == request.Name && h.Id != request.Id, cancellationToken: cancellationToken);
        if (duplicateHalaqas.Any())
        {
            throw new BadRequestException($"A Halaqa with the name '{request.Name}' already exists.");
        }

        halaqa.Name = request.Name;
        halaqa.Description = request.Description;
        halaqa.GenderType = request.GenderType;
        halaqa.Capacity = request.Capacity;
        halaqa.IsActive = request.IsActive;

        _unitOfWork.Repository<Halaqa>().Update(halaqa);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new HalaqaDto
        {
            Id = halaqa.Id,
            Name = halaqa.Name,
            Description = halaqa.Description,
            GenderType = halaqa.GenderType,
            Capacity = halaqa.Capacity,
            IsActive = halaqa.IsActive
        };
    }
}
