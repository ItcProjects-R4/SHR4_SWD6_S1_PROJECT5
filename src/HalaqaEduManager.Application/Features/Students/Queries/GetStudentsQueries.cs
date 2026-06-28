using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using HalaqaEduManager.Application.DTOs;
using HalaqaEduManager.Application.Interfaces;
using HalaqaEduManager.Application.Exceptions;
using HalaqaEduManager.Domain.Entities;
using MediatR;

namespace HalaqaEduManager.Application.Features.Students.Queries;

public record GetStudentByIdQuery(Guid Id) : IRequest<StudentDto>;

public record GetStudentsListQuery(Guid? TeacherUserId = null) : IRequest<List<StudentDto>>;

public class GetStudentsQueryHandlers :
    IRequestHandler<GetStudentByIdQuery, StudentDto>,
    IRequestHandler<GetStudentsListQuery, List<StudentDto>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetStudentsQueryHandlers(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<StudentDto> Handle(GetStudentByIdQuery request, CancellationToken cancellationToken)
    {
        var students = await _unitOfWork.Repository<Student>().GetAsync(
            predicate: s => s.Id == request.Id,
            includeString: "User,StudentGuardians.Guardian.PhoneNumbers,StudentGuardians.Guardian.User,StudentHalaqas.Halaqa",
            cancellationToken: cancellationToken);

        var student = students.FirstOrDefault();
        if (student == null)
        {
            throw new NotFoundException("Student not found.");
        }

        return MapToDto(student);
    }

    public async Task<List<StudentDto>> Handle(GetStudentsListQuery request, CancellationToken cancellationToken)
    {
        IReadOnlyList<Student> students;

        if (request.TeacherUserId.HasValue)
        {
            // Find the teacher by their UserId
            var teachers = await _unitOfWork.Repository<Teacher>().GetAsync(
                predicate: t => t.UserId == request.TeacherUserId.Value,
                cancellationToken: cancellationToken);
            
            var teacher = teachers.FirstOrDefault();
            if (teacher == null)
            {
                return new List<StudentDto>();
            }

            // Get all halaqas assigned to this teacher
            var teacherHalaqas = await _unitOfWork.Repository<HalaqaTeacher>().GetAsync(
                predicate: ht => ht.TeacherId == teacher.Id && ht.IsActive,
                cancellationToken: cancellationToken);

            var halaqaIds = teacherHalaqas.Select(ht => ht.HalaqaId).ToList();

            // Get all students enrolled in those halaqas
            var studentHalaqas = await _unitOfWork.Repository<StudentHalaqa>().GetAsync(
                predicate: sh => halaqaIds.Contains(sh.HalaqaId) && sh.IsCurrent,
                cancellationToken: cancellationToken);

            var studentIds = studentHalaqas.Select(sh => sh.StudentId).Distinct().ToList();

            if (!studentIds.Any())
            {
                return new List<StudentDto>();
            }

            students = await _unitOfWork.Repository<Student>().GetAsync(
                predicate: s => studentIds.Contains(s.Id),
                includeString: "User,StudentGuardians.Guardian.PhoneNumbers,StudentGuardians.Guardian.User,StudentHalaqas.Halaqa",
                cancellationToken: cancellationToken);
        }
        else
        {
            students = await _unitOfWork.Repository<Student>().GetAsync(
                includeString: "User,StudentGuardians.Guardian.PhoneNumbers,StudentGuardians.Guardian.User,StudentHalaqas.Halaqa",
                cancellationToken: cancellationToken);
        }

        return students.Select(MapToDto).ToList();
    }

    private static StudentDto MapToDto(Student student)
    {
        return new StudentDto
        {
            Id = student.Id,
            UserId = student.UserId,
            FirstName = student.FirstName,
            LastName = student.LastName,
            DateOfBirth = student.DateOfBirth,
            Gender = student.Gender,
            Level = student.Level,
            EnrollmentDate = student.EnrollmentDate,
            IsActive = student.IsActive,
            Email = student.User?.Email,
            Guardians = student.StudentGuardians.Select(sg => new StudentGuardianDto
            {
                GuardianId = sg.GuardianId,
                GuardianName = sg.Guardian != null ? $"{sg.Guardian.FirstName} {sg.Guardian.LastName}" : "Unknown",
                RelationshipType = sg.RelationshipType,
                IsPrimary = sg.IsPrimary,
                Email = sg.Guardian?.User?.Email,
                PhoneNumbers = sg.Guardian != null && sg.Guardian.PhoneNumbers != null
                    ? sg.Guardian.PhoneNumbers.Select(p => p.PhoneNumber).ToList()
                    : new List<string>()
            }).ToList(),
            Halaqas = student.StudentHalaqas.Select(sh => new StudentHalaqaDto
            {
                HalaqaId = sh.HalaqaId,
                HalaqaName = sh.Halaqa != null ? sh.Halaqa.Name : "Unknown",
                JoinDate = sh.JoinDate,
                LeaveDate = sh.LeaveDate,
                IsCurrent = sh.IsCurrent
            }).ToList()
        };
    }
}
