using System;
using System.Threading;
using System.Threading.Tasks;
using HalaqaEduManager.Application.DTOs;
using HalaqaEduManager.Application.Exceptions;
using HalaqaEduManager.Application.Interfaces;
using HalaqaEduManager.Domain.Entities;
using MediatR;

namespace HalaqaEduManager.Application.Features.CoCurriculums.Commands;

public record CreateCoCurriculumCommand(string Name, string? Description) : IRequest<CoCurriculumDto>;

public class CreateCoCurriculumCommandHandler : IRequestHandler<CreateCoCurriculumCommand, CoCurriculumDto>
{
    private readonly IUnitOfWork _unitOfWork;

    public CreateCoCurriculumCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<CoCurriculumDto> Handle(CreateCoCurriculumCommand request, CancellationToken cancellationToken)
    {
        var existing = await _unitOfWork.Repository<CoCurriculum>().GetAsync(c => c.Name == request.Name, cancellationToken: cancellationToken);
        if (existing.Any())
        {
            throw new BadRequestException($"Co-Curriculum with the name '{request.Name}' already exists.");
        }

        var coCurriculum = new CoCurriculum
        {
            Name = request.Name,
            Description = request.Description,
            IsActive = true
        };

        await _unitOfWork.Repository<CoCurriculum>().AddAsync(coCurriculum, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new CoCurriculumDto
        {
            Id = coCurriculum.Id,
            Name = coCurriculum.Name,
            Description = coCurriculum.Description,
            IsActive = coCurriculum.IsActive
        };
    }
}
