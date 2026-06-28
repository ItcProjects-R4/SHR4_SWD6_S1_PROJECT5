using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using HalaqaEduManager.Application.Exceptions;
using HalaqaEduManager.Application.Interfaces;
using HalaqaEduManager.Domain.Entities;
using HalaqaEduManager.Domain.Enums;
using MediatR;

namespace HalaqaEduManager.Application.Features.CoCurriculums.Commands;

public record AssignTeacherToCoCurriculumCommand(
    Guid CoCurriculumId,
    Guid TeacherId,
    DateOnly StartDate) : IRequest<bool>;

public record RemoveTeacherFromCoCurriculumCommand(
    Guid CoCurriculumId,
    Guid TeacherId,
    DateOnly EndDate) : IRequest<bool>;

public record EnrollStudentInCoCurriculumCommand(
    Guid CoCurriculumId,
    Guid StudentId,
    DateOnly StartDate) : IRequest<bool>;

public record UpdateStudentCoCurriculumGradeCommand(
    Guid CoCurriculumId,
    Guid StudentId,
    CoCurriculumStatus Status,
    decimal? Grade,
    DateOnly? EndDate) : IRequest<bool>;

public class CoCurriculumAssignmentHandlers :
    IRequestHandler<AssignTeacherToCoCurriculumCommand, bool>,
    IRequestHandler<RemoveTeacherFromCoCurriculumCommand, bool>,
    IRequestHandler<EnrollStudentInCoCurriculumCommand, bool>,
    IRequestHandler<UpdateStudentCoCurriculumGradeCommand, bool>
{
    private readonly IUnitOfWork _unitOfWork;

    public CoCurriculumAssignmentHandlers(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<bool> Handle(AssignTeacherToCoCurriculumCommand request, CancellationToken cancellationToken)
    {
        var subject = await _unitOfWork.Repository<CoCurriculum>().GetByIdAsync(request.CoCurriculumId, cancellationToken);
        if (subject == null) throw new NotFoundException("Co-Curriculum subject not found.");

        var teacher = await _unitOfWork.Repository<Teacher>().GetByIdAsync(request.TeacherId, cancellationToken);
        if (teacher == null) throw new NotFoundException("Teacher not found.");

        var existing = await _unitOfWork.Repository<TeacherCoCurriculum>().GetAsync(
            predicate: tc => tc.CoCurriculumId == request.CoCurriculumId && tc.TeacherId == request.TeacherId && tc.IsActive,
            disableTracking: false,
            cancellationToken: cancellationToken);

        if (existing.Any())
        {
            var assignment = existing.First();
            assignment.StartDate = request.StartDate;
            _unitOfWork.Repository<TeacherCoCurriculum>().Update(assignment);
        }
        else
        {
            var assignment = new TeacherCoCurriculum
            {
                CoCurriculumId = request.CoCurriculumId,
                TeacherId = request.TeacherId,
                StartDate = request.StartDate,
                IsActive = true
            };
            await _unitOfWork.Repository<TeacherCoCurriculum>().AddAsync(assignment, cancellationToken);
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> Handle(RemoveTeacherFromCoCurriculumCommand request, CancellationToken cancellationToken)
    {
        var existing = await _unitOfWork.Repository<TeacherCoCurriculum>().GetAsync(
            predicate: tc => tc.CoCurriculumId == request.CoCurriculumId && tc.TeacherId == request.TeacherId && tc.IsActive,
            disableTracking: false,
            cancellationToken: cancellationToken);

        var assignment = existing.FirstOrDefault();
        if (assignment == null) throw new NotFoundException("Active teacher assignment not found.");

        assignment.IsActive = false;
        assignment.EndDate = request.EndDate;

        _unitOfWork.Repository<TeacherCoCurriculum>().Update(assignment);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> Handle(EnrollStudentInCoCurriculumCommand request, CancellationToken cancellationToken)
    {
        var subject = await _unitOfWork.Repository<CoCurriculum>().GetByIdAsync(request.CoCurriculumId, cancellationToken);
        if (subject == null) throw new NotFoundException("Co-Curriculum subject not found.");

        var student = await _unitOfWork.Repository<Student>().GetByIdAsync(request.StudentId, cancellationToken);
        if (student == null) throw new NotFoundException("Student not found.");

        var existing = await _unitOfWork.Repository<StudentCoCurriculum>().GetAsync(
            predicate: sc => sc.CoCurriculumId == request.CoCurriculumId && sc.StudentId == request.StudentId && sc.Status == CoCurriculumStatus.Enrolled,
            disableTracking: false,
            cancellationToken: cancellationToken);

        if (existing.Any())
        {
            throw new BadRequestException("Student is already enrolled in this subject.");
        }

        var enrollment = new StudentCoCurriculum
        {
            CoCurriculumId = request.CoCurriculumId,
            StudentId = request.StudentId,
            StartDate = request.StartDate,
            Status = CoCurriculumStatus.Enrolled
        };

        await _unitOfWork.Repository<StudentCoCurriculum>().AddAsync(enrollment, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> Handle(UpdateStudentCoCurriculumGradeCommand request, CancellationToken cancellationToken)
    {
        var existing = await _unitOfWork.Repository<StudentCoCurriculum>().GetAsync(
            predicate: sc => sc.CoCurriculumId == request.CoCurriculumId && sc.StudentId == request.StudentId && sc.Status == CoCurriculumStatus.Enrolled,
            disableTracking: false,
            cancellationToken: cancellationToken);

        var enrollment = existing.FirstOrDefault();
        if (enrollment == null) throw new NotFoundException("Active student enrollment not found.");

        enrollment.Status = request.Status;
        enrollment.Grade = request.Grade;
        if (request.EndDate.HasValue)
        {
            enrollment.EndDate = request.EndDate;
        }

        _unitOfWork.Repository<StudentCoCurriculum>().Update(enrollment);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return true;
    }
}
