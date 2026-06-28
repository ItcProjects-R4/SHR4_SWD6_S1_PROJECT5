using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using HalaqaEduManager.Application.DTOs;
using HalaqaEduManager.Application.Interfaces;
using HalaqaEduManager.Application.Exceptions;
using HalaqaEduManager.Domain.Entities;
using HalaqaEduManager.Domain.Enums;
using MediatR;

namespace HalaqaEduManager.Application.Features.Operations.Commands;

public record StudentAttendanceInput(Guid StudentId, AttendanceStatus Status, string? Notes);

public record RecordAttendanceCommand(
    Guid HalaqaId,
    DateOnly AttendanceDate,
    Guid RecordedByTeacherId,
    List<StudentAttendanceInput> Students) : IRequest<bool>;

public record GetHalaqaAttendanceQuery(Guid HalaqaId, DateOnly Date) : IRequest<List<AttendanceDto>>;

public class AttendanceOperationsHandlers :
    IRequestHandler<RecordAttendanceCommand, bool>,
    IRequestHandler<GetHalaqaAttendanceQuery, List<AttendanceDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;

    public AttendanceOperationsHandlers(IUnitOfWork unitOfWork, ICurrentUserService currentUserService)
    {
        _unitOfWork = unitOfWork;
        _currentUserService = currentUserService;
    }

    public async Task<bool> Handle(RecordAttendanceCommand request, CancellationToken cancellationToken)
    {
        var halaqa = await _unitOfWork.Repository<Halaqa>().GetByIdAsync(request.HalaqaId, cancellationToken);
        if (halaqa == null)
        {
            throw new NotFoundException("Halaqa not found.");
        }

        var teacher = await _unitOfWork.Repository<Teacher>().GetByIdAsync(request.RecordedByTeacherId, cancellationToken);
        if (teacher == null)
        {
            throw new NotFoundException("Teacher not found.");
        }

        // Authorization check: Verify the teacher is authorized to record attendance for this halaqa
        if (!_currentUserService.HasRole("Admin"))
        {
            var teacherHalaqas = await _unitOfWork.Repository<HalaqaTeacher>().GetAsync(
                predicate: ht => ht.TeacherId == request.RecordedByTeacherId && ht.HalaqaId == request.HalaqaId,
                cancellationToken: cancellationToken);

            if (!teacherHalaqas.Any())
            {
                throw new BadRequestException("Teacher is not authorized to record attendance for this halaqa. They must be assigned to this halaqa.");
            }
        }

        // Check existing attendance entries for this date and Halaqa
        var existingAttendance = await _unitOfWork.Repository<Attendance>().GetAsync(
            predicate: a => a.HalaqaId == request.HalaqaId && a.AttendanceDate == request.AttendanceDate,
            disableTracking: false,
            cancellationToken: cancellationToken);

        foreach (var studentInput in request.Students)
        {
            var student = await _unitOfWork.Repository<Student>().GetByIdAsync(studentInput.StudentId, cancellationToken);
            if (student == null) continue; // skip if student not found

            var record = existingAttendance.FirstOrDefault(a => a.StudentId == studentInput.StudentId);
            if (record != null)
            {
                record.Status = studentInput.Status;
                record.RecordedByTeacherId = request.RecordedByTeacherId;
                record.Notes = studentInput.Notes;
                _unitOfWork.Repository<Attendance>().Update(record);
            }
            else
            {
                var newRecord = new Attendance
                {
                    HalaqaId = request.HalaqaId,
                    StudentId = studentInput.StudentId,
                    AttendanceDate = request.AttendanceDate,
                    Status = studentInput.Status,
                    RecordedByTeacherId = request.RecordedByTeacherId,
                    Notes = studentInput.Notes
                };
                await _unitOfWork.Repository<Attendance>().AddAsync(newRecord, cancellationToken);
            }
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<List<AttendanceDto>> Handle(GetHalaqaAttendanceQuery request, CancellationToken cancellationToken)
    {
        var attendanceList = await _unitOfWork.Repository<Attendance>().GetAsync(
            predicate: a => a.HalaqaId == request.HalaqaId && a.AttendanceDate == request.Date,
            includeString: "Student,Halaqa,RecordedByTeacher",
            cancellationToken: cancellationToken);

        return attendanceList.Select(a => new AttendanceDto
        {
            Id = a.Id,
            StudentId = a.StudentId,
            StudentName = $"{a.Student.FirstName} {a.Student.LastName}",
            HalaqaId = a.HalaqaId,
            HalaqaName = a.Halaqa.Name,
            AttendanceDate = a.AttendanceDate,
            Status = a.Status,
            RecordedByTeacherId = a.RecordedByTeacherId,
            RecordedByTeacherName = a.RecordedByTeacher != null ? $"{a.RecordedByTeacher.FirstName} {a.RecordedByTeacher.LastName}" : null,
            Notes = a.Notes,
            CreatedAt = a.CreatedAt
        }).ToList();
    }
}
