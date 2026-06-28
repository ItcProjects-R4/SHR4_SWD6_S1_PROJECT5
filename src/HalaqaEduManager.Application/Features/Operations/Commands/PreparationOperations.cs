using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using HalaqaEduManager.Application.DTOs;
using HalaqaEduManager.Application.Exceptions;
using HalaqaEduManager.Application.Interfaces;
using HalaqaEduManager.Domain.Entities;
using HalaqaEduManager.Domain.Enums;
using MediatR;

namespace HalaqaEduManager.Application.Features.Operations.Commands;

public record RecordPreparationCommand(
    Guid StudentId,
    Guid? TeacherId,
    Guid SurahId,
    Guid? HalaqaId,
    DateTime PreparationDate,
    DateTime? DueDate,
    PreparationType Type,
    PreparationStatus Status,
    int StartingAyah,
    int EndingAyah,
    string? Notes) : IRequest<PreparationDto>;

public record GetStudentPreparationsQuery(Guid StudentId) : IRequest<List<PreparationDto>>;

public class PreparationOperationsHandlers :
    IRequestHandler<RecordPreparationCommand, PreparationDto>,
    IRequestHandler<GetStudentPreparationsQuery, List<PreparationDto>>
{
    private readonly IUnitOfWork _unitOfWork;

    public PreparationOperationsHandlers(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<PreparationDto> Handle(RecordPreparationCommand request, CancellationToken cancellationToken)
    {
        var student = await _unitOfWork.Repository<Student>().GetByIdAsync(request.StudentId, cancellationToken);
        if (student == null)
        {
            throw new NotFoundException("Student not found.");
        }

        Teacher? validatedTeacher = null;
        if (request.TeacherId.HasValue)
        {
            validatedTeacher = await _unitOfWork.Repository<Teacher>().GetByIdAsync(request.TeacherId.Value, cancellationToken);
            if (validatedTeacher == null)
            {
                throw new NotFoundException("Teacher not found.");
            }
        }

        var surah = await _unitOfWork.Repository<Surah>().GetByIdAsync(request.SurahId, cancellationToken);
        if (surah == null)
        {
            throw new NotFoundException("Surah not found.");
        }

        if (request.HalaqaId.HasValue)
        {
            var halaqa = await _unitOfWork.Repository<Halaqa>().GetByIdAsync(request.HalaqaId.Value, cancellationToken);
            if (halaqa == null)
            {
                throw new NotFoundException("Halaqa not found.");
            }
        }

        var preparation = new Preparation
        {
            StudentId = request.StudentId,
            TeacherId = request.TeacherId,
            SurahId = request.SurahId,
            HalaqaId = request.HalaqaId,
            PreparationDate = request.PreparationDate,
            DueDate = request.DueDate,
            Type = request.Type,
            Status = request.Status,
            StartingAyah = request.StartingAyah,
            EndingAyah = request.EndingAyah,
            Notes = request.Notes
        };

        await _unitOfWork.Repository<Preparation>().AddAsync(preparation, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        // Use the already-fetched teacher reference instead of re-fetching from DB
        string? teacherName = validatedTeacher != null ? $"{validatedTeacher.FirstName} {validatedTeacher.LastName}" : null;

        return new PreparationDto
        {
            Id = preparation.Id,
            StudentId = preparation.StudentId,
            StudentName = $"{student.FirstName} {student.LastName}",
            TeacherId = preparation.TeacherId,
            TeacherName = teacherName,
            SurahId = preparation.SurahId,
            SurahNumber = surah.Number,
            SurahNameArabic = surah.NameArabic,
            SurahNameEnglish = surah.NameEnglish ?? string.Empty,
            HalaqaId = preparation.HalaqaId,
            PreparationDate = preparation.PreparationDate,
            DueDate = preparation.DueDate,
            Type = preparation.Type,
            Status = preparation.Status,
            StartingAyah = preparation.StartingAyah,
            EndingAyah = preparation.EndingAyah,
            Notes = preparation.Notes,
            CreatedAt = preparation.CreatedAt
        };
    }

    public async Task<List<PreparationDto>> Handle(GetStudentPreparationsQuery request, CancellationToken cancellationToken)
    {
        var preparations = await _unitOfWork.Repository<Preparation>().GetAsync(
            predicate: p => p.StudentId == request.StudentId,
            includeString: "Student,Teacher,Surah,Halaqa",
            cancellationToken: cancellationToken);

        return preparations.Select(p => new PreparationDto
        {
            Id = p.Id,
            StudentId = p.StudentId,
            StudentName = $"{p.Student.FirstName} {p.Student.LastName}",
            TeacherId = p.TeacherId,
            TeacherName = p.Teacher != null ? $"{p.Teacher.FirstName} {p.Teacher.LastName}" : null,
            SurahId = p.SurahId,
            SurahNumber = p.Surah.Number,
            SurahNameArabic = p.Surah.NameArabic,
            SurahNameEnglish = p.Surah.NameEnglish ?? string.Empty,
            HalaqaId = p.HalaqaId,
            HalaqaName = p.Halaqa != null ? p.Halaqa.Name : null,
            PreparationDate = p.PreparationDate,
            DueDate = p.DueDate,
            Type = p.Type,
            Status = p.Status,
            StartingAyah = p.StartingAyah,
            EndingAyah = p.EndingAyah,
            Notes = p.Notes,
            CreatedAt = p.CreatedAt
        }).OrderByDescending(p => p.PreparationDate).ToList();
    }
}
