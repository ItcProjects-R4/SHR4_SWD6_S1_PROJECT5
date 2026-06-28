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

namespace HalaqaEduManager.Application.Features.Teachers.Commands;

public record CreateTeacherSupervisionCommand(
    Guid SupervisorTeacherId,
    Guid TeacherId,
    DateOnly SupervisionDate,
    decimal GradeOfManagement,
    decimal GradeOfDiscipline,
    decimal GradeOfScientificAbility,
    string? Notes) : IRequest<TeacherSupervisionDto>;

public record GetTeacherSupervisionsQuery(Guid TeacherId) : IRequest<List<TeacherSupervisionDto>>;

public class TeacherSupervisionHandlers :
    IRequestHandler<CreateTeacherSupervisionCommand, TeacherSupervisionDto>,
    IRequestHandler<GetTeacherSupervisionsQuery, List<TeacherSupervisionDto>>
{
    private readonly IUnitOfWork _unitOfWork;

    public TeacherSupervisionHandlers(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<TeacherSupervisionDto> Handle(CreateTeacherSupervisionCommand request, CancellationToken cancellationToken)
    {
        var supervisor = await _unitOfWork.Repository<Teacher>().GetByIdAsync(request.SupervisorTeacherId, cancellationToken);
        var teacher = await _unitOfWork.Repository<Teacher>().GetByIdAsync(request.TeacherId, cancellationToken);

        if (supervisor == null || teacher == null)
        {
            throw new NotFoundException("Supervisor or Teacher not found.");
        }

        var supervision = new TeacherSupervision
        {
            SupervisorTeacherId = request.SupervisorTeacherId,
            TeacherId = request.TeacherId,
            SupervisionDate = request.SupervisionDate,
            GradeOfManagement = request.GradeOfManagement,
            GradeOfDiscipline = request.GradeOfDiscipline,
            GradeOfScientificAbility = request.GradeOfScientificAbility,
            Notes = request.Notes
        };

        await _unitOfWork.Repository<TeacherSupervision>().AddAsync(supervision, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new TeacherSupervisionDto
        {
            Id = supervision.Id,
            SupervisorTeacherId = supervision.SupervisorTeacherId,
            SupervisorName = $"{supervisor.FirstName} {supervisor.LastName}",
            TeacherId = supervision.TeacherId,
            TeacherName = $"{teacher.FirstName} {teacher.LastName}",
            SupervisionDate = supervision.SupervisionDate,
            GradeOfManagement = supervision.GradeOfManagement,
            GradeOfDiscipline = supervision.GradeOfDiscipline,
            GradeOfScientificAbility = supervision.GradeOfScientificAbility,
            Notes = supervision.Notes
        };
    }

    public async Task<List<TeacherSupervisionDto>> Handle(GetTeacherSupervisionsQuery request, CancellationToken cancellationToken)
    {
        var supervisions = await _unitOfWork.Repository<TeacherSupervision>().GetAsync(
            predicate: s => s.TeacherId == request.TeacherId,
            includeString: "SupervisorTeacher,Teacher",
            cancellationToken: cancellationToken);

        return supervisions.Select(s => new TeacherSupervisionDto
        {
            Id = s.Id,
            SupervisorTeacherId = s.SupervisorTeacherId,
            SupervisorName = $"{s.SupervisorTeacher.FirstName} {s.SupervisorTeacher.LastName}",
            TeacherId = s.TeacherId,
            TeacherName = $"{s.Teacher.FirstName} {s.Teacher.LastName}",
            SupervisionDate = s.SupervisionDate,
            GradeOfManagement = s.GradeOfManagement,
            GradeOfDiscipline = s.GradeOfDiscipline,
            GradeOfScientificAbility = s.GradeOfScientificAbility,
            Notes = s.Notes
        }).ToList();
    }
}
