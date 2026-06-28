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

public record RecordRecitationCommand(
    Guid StudentId,
    Guid TeacherId,
    Guid StartingSurahId,
    Guid EndingSurahId,
    Guid? HalaqaId,
    DateTime RecitationDate,
    RecitationType Type,
    int StartingAyah,
    int EndingAyah,
    decimal Grade,
    string? Notes) : IRequest<RecitationDto>;

public record GetStudentRecitationsQuery(Guid StudentId) : IRequest<List<RecitationDto>>;

public class RecitationOperationsHandlers :
    IRequestHandler<RecordRecitationCommand, RecitationDto>,
    IRequestHandler<GetStudentRecitationsQuery, List<RecitationDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;

    public RecitationOperationsHandlers(IUnitOfWork unitOfWork, ICurrentUserService currentUserService)
    {
        _unitOfWork = unitOfWork;
        _currentUserService = currentUserService;
    }

    public async Task<RecitationDto> Handle(RecordRecitationCommand request, CancellationToken cancellationToken)
    {
        var student = await _unitOfWork.Repository<Student>().GetByIdAsync(request.StudentId, cancellationToken);
        if (student == null)
        {
            throw new NotFoundException("Student not found.");
        }

        var teacher = await _unitOfWork.Repository<Teacher>().GetByIdAsync(request.TeacherId, cancellationToken);
        if (teacher == null && _currentUserService.UserId.HasValue)
        {
            // If the frontend supplied the authenticated user id instead of the teacher entity id,
            // allow resolving the teacher by UserId for teachers that are linked to the current user.
            var mappedTeachers = await _unitOfWork.Repository<Teacher>().GetAsync(
                predicate: t => t.UserId == _currentUserService.UserId.Value,
                cancellationToken: cancellationToken);
            teacher = mappedTeachers.FirstOrDefault();
        }

        if (teacher == null)
        {
            throw new NotFoundException("Teacher not found.");
        }

        var teacherId = teacher.Id;

        // Authorization check: Verify the teacher is authorized to record for this student
        // Teacher can record if:
        // 1. They are assigned to the same halaqa as the student, OR
        // 2. The recording user is an Admin
        if (_currentUserService.HasRole("Admin"))
        {
            // Admin can record for any student
        }
        else
        {
            // Check if teacher is assigned to the same halaqa as the student
            var studentHalaqas = await _unitOfWork.Repository<StudentHalaqa>().GetAsync(
                predicate: sh => sh.StudentId == request.StudentId && sh.IsCurrent,
                cancellationToken: cancellationToken);

            var teacherHalaqas = await _unitOfWork.Repository<HalaqaTeacher>().GetAsync(
                predicate: ht => ht.TeacherId == teacherId,
                cancellationToken: cancellationToken);

            var hasCommonHalaqa = studentHalaqas.Any(sh => teacherHalaqas.Any(th => th.HalaqaId == sh.HalaqaId));

            if (!hasCommonHalaqa)
            {
                throw new BadRequestException("Teacher is not authorized to record recitation for this student. They must be assigned to the same halaqa.");
            }
        }

        // Check for duplicate recitation on the same day with the exact same range and type
        var recitationDate = request.RecitationDate.Date;
        var existingRecitation = await _unitOfWork.Repository<Recitation>().GetAsync(
            predicate: r => r.StudentId == request.StudentId
                        && r.TeacherId == teacherId
                        && r.RecitationDate.Date == recitationDate
                        && r.SurahId == request.StartingSurahId
                        && r.EndingSurahId == request.EndingSurahId
                        && r.StartingAyah == request.StartingAyah
                        && r.EndingAyah == request.EndingAyah
                        && r.Type == request.Type,
            cancellationToken: cancellationToken);

        if (existingRecitation.Any())
        {
            throw new BadRequestException($"A recitation for this student by this teacher already exists on {recitationDate:yyyy-MM-dd} with the same range. Please update the existing record instead.");
        }

        var startingSurah = await _unitOfWork.Repository<Surah>().GetByIdAsync(request.StartingSurahId, cancellationToken);
        if (startingSurah == null)
        {
            throw new NotFoundException("Starting Surah not found.");
        }

        var endingSurah = await _unitOfWork.Repository<Surah>().GetByIdAsync(request.EndingSurahId, cancellationToken);
        if (endingSurah == null)
        {
            throw new NotFoundException("Ending Surah not found.");
        }

        if (request.HalaqaId.HasValue)
        {
            var halaqa = await _unitOfWork.Repository<Halaqa>().GetByIdAsync(request.HalaqaId.Value, cancellationToken);
            if (halaqa == null)
            {
                throw new NotFoundException("Halaqa not found.");
            }
        }

        if (startingSurah.Number > endingSurah.Number)
        {
            throw new BadRequestException("Starting Surah must be the same as or come before Ending Surah.");
        }

        var recitation = new Recitation
        {
            StudentId = request.StudentId,
            TeacherId = teacherId,
            SurahId = request.StartingSurahId,
            EndingSurahId = request.EndingSurahId,
            HalaqaId = request.HalaqaId,
            RecitationDate = request.RecitationDate,
            Type = request.Type,
            StartingAyah = request.StartingAyah,
            EndingAyah = request.EndingAyah,
            Grade = request.Grade,
            Notes = request.Notes
        };

        await _unitOfWork.Repository<Recitation>().AddAsync(recitation, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new RecitationDto
        {
            Id = recitation.Id,
            StudentId = recitation.StudentId,
            StudentName = $"{student.FirstName} {student.LastName}",
            TeacherId = recitation.TeacherId,
            TeacherName = $"{teacher.FirstName} {teacher.LastName}",
            SurahId = recitation.SurahId,
            SurahNumber = startingSurah.Number,
            SurahNameArabic = startingSurah.NameArabic,
            SurahNameEnglish = startingSurah.NameEnglish ?? string.Empty,
            EndingSurahId = recitation.EndingSurahId,
            EndingSurahNumber = endingSurah.Number,
            EndingSurahNameArabic = endingSurah.NameArabic,
            EndingSurahNameEnglish = endingSurah.NameEnglish ?? string.Empty,
            HalaqaId = recitation.HalaqaId,
            HalaqaName = recitation.Halaqa != null ? recitation.Halaqa.Name : null,
            RecitationDate = recitation.RecitationDate,
            Type = recitation.Type,
            StartingAyah = recitation.StartingAyah,
            EndingAyah = recitation.EndingAyah,
            Grade = recitation.Grade,
            Notes = recitation.Notes,
            CreatedAt = recitation.CreatedAt
        };
    }

    public async Task<List<RecitationDto>> Handle(GetStudentRecitationsQuery request, CancellationToken cancellationToken)
    {
        var recitations = await _unitOfWork.Repository<Recitation>().GetAsync(
            predicate: r => r.StudentId == request.StudentId,
            includeString: "Student,Teacher,Surah,EndingSurah,Halaqa",
            cancellationToken: cancellationToken);

        return recitations.Select(r => new RecitationDto
        {
            Id = r.Id,
            StudentId = r.StudentId,
            StudentName = $"{r.Student.FirstName} {r.Student.LastName}",
            TeacherId = r.TeacherId,
            TeacherName = $"{r.Teacher.FirstName} {r.Teacher.LastName}",
            SurahId = r.SurahId,
            SurahNumber = r.Surah.Number,
            SurahNameArabic = r.Surah.NameArabic,
            SurahNameEnglish = r.Surah.NameEnglish ?? string.Empty,
            EndingSurahId = r.EndingSurahId,
            EndingSurahNumber = r.EndingSurah.Number,
            EndingSurahNameArabic = r.EndingSurah.NameArabic,
            EndingSurahNameEnglish = r.EndingSurah.NameEnglish ?? string.Empty,
            HalaqaId = r.HalaqaId,
            HalaqaName = r.Halaqa != null ? r.Halaqa.Name : null,
            RecitationDate = r.RecitationDate,
            Type = r.Type,
            StartingAyah = r.StartingAyah,
            EndingAyah = r.EndingAyah,
            Grade = r.Grade,
            Notes = r.Notes,
            CreatedAt = r.CreatedAt
        }).OrderByDescending(r => r.RecitationDate).ToList();
    }
}
