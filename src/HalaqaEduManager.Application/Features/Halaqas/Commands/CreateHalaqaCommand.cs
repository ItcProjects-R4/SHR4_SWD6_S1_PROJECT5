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

public record CreateHalaqaCommand(
    string Name,
    string? Description,
    GenderType GenderType,
    int? Capacity) : IRequest<HalaqaDto>;

public class CreateHalaqaCommandHandler : IRequestHandler<CreateHalaqaCommand, HalaqaDto>
{
    private readonly IUnitOfWork _unitOfWork;

    public CreateHalaqaCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<HalaqaDto> Handle(CreateHalaqaCommand request, CancellationToken cancellationToken)
    {
        var halaqas = await _unitOfWork.Repository<Halaqa>().GetAsync(h => h.Name == request.Name, cancellationToken: cancellationToken);
        if (halaqas.Any())
        {
            throw new BadRequestException($"A Halaqa with the name '{request.Name}' already exists.");
        }

        var halaqa = new Halaqa
        {
            Name = request.Name,
            Description = request.Description,
            GenderType = request.GenderType,
            Capacity = request.Capacity,
            IsActive = true
        };

        await _unitOfWork.Repository<Halaqa>().AddAsync(halaqa, cancellationToken);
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
