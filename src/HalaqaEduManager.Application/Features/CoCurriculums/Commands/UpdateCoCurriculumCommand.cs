using System;
using System.Threading;
using System.Threading.Tasks;
using HalaqaEduManager.Application.DTOs;
using HalaqaEduManager.Application.Exceptions;
using HalaqaEduManager.Application.Interfaces;
using HalaqaEduManager.Domain.Entities;
using MediatR;

namespace HalaqaEduManager.Application.Features.CoCurriculums.Commands;

public record UpdateCoCurriculumCommand(Guid Id, string Name, string? Description, bool IsActive) : IRequest<CoCurriculumDto>;

public class UpdateCoCurriculumCommandHandler : IRequestHandler<UpdateCoCurriculumCommand, CoCurriculumDto>
{
    private readonly IUnitOfWork _unitOfWork;

    public UpdateCoCurriculumCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<CoCurriculumDto> Handle(UpdateCoCurriculumCommand request, CancellationToken cancellationToken)
    {
        var coCurriculum = await _unitOfWork.Repository<CoCurriculum>().GetByIdAsync(request.Id, cancellationToken);
        if (coCurriculum == null)
        {
            throw new NotFoundException("Co-Curriculum not found.");
        }

        var existing = await _unitOfWork.Repository<CoCurriculum>().GetAsync(c => c.Name == request.Name && c.Id != request.Id, cancellationToken: cancellationToken);
        if (existing.Any())
        {
            throw new BadRequestException($"Co-Curriculum with the name '{request.Name}' already exists.");
        }

        coCurriculum.Name = request.Name;
        coCurriculum.Description = request.Description;
        coCurriculum.IsActive = request.IsActive;

        _unitOfWork.Repository<CoCurriculum>().Update(coCurriculum);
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
