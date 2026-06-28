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

public record UpdateTeacherCommand(
    Guid Id,
    Guid? UserId,
    string FirstName,
    string LastName,
    DateOnly DateOfBirth,
    string ScientificLevel,
    DateOnly HireDate,
    bool IsActive,
    List<string> PhoneNumbers,
    List<TeacherScientificAchievementDto> ScientificAchievements) : IRequest<TeacherDto>;

public class UpdateTeacherCommandHandler : IRequestHandler<UpdateTeacherCommand, TeacherDto>
{
    private readonly IUnitOfWork _unitOfWork;

    public UpdateTeacherCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<TeacherDto> Handle(UpdateTeacherCommand request, CancellationToken cancellationToken)
    {
        var teachers = await _unitOfWork.Repository<Teacher>().GetAsync(
            predicate: t => t.Id == request.Id,
            includeString: "PhoneNumbers,ScientificAchievements",
            disableTracking: false,
            cancellationToken: cancellationToken);

        var teacher = teachers.FirstOrDefault();
        if (teacher == null)
        {
            throw new NotFoundException("Teacher profile not found.");
        }

        if (request.UserId.HasValue && request.UserId != teacher.UserId)
        {
            var user = await _unitOfWork.Repository<ApplicationUser>().GetByIdAsync(request.UserId.Value, cancellationToken);
            if (user == null)
            {
                throw new NotFoundException("Linked user not found.");
            }

            var existingTeachers = await _unitOfWork.Repository<Teacher>().GetAsync(t => t.UserId == request.UserId.Value && t.Id != teacher.Id, cancellationToken: cancellationToken);
            if (existingTeachers.Any())
            {
                throw new BadRequestException("A teacher profile already exists for this user.");
            }
        }

        teacher.UserId = request.UserId;
        teacher.FirstName = request.FirstName;
        teacher.LastName = request.LastName;
        teacher.DateOfBirth = request.DateOfBirth;
        teacher.ScientificLevel = request.ScientificLevel;
        teacher.HireDate = request.HireDate;
        teacher.IsActive = request.IsActive;

        // Update Phone Numbers
        foreach (var existingPhone in teacher.PhoneNumbers.ToList())
        {
            _unitOfWork.Repository<TeacherPhoneNumber>().Delete(existingPhone);
        }
        teacher.PhoneNumbers.Clear();

        if (request.PhoneNumbers != null)
        {
            foreach (var phone in request.PhoneNumbers)
            {
                teacher.PhoneNumbers.Add(new TeacherPhoneNumber
                {
                    PhoneNumber = phone,
                    IsPrimary = teacher.PhoneNumbers.Count == 0
                });
            }
        }

        // Update Achievements
        foreach (var existingAch in teacher.ScientificAchievements.ToList())
        {
            _unitOfWork.Repository<TeacherScientificAchievement>().Delete(existingAch);
        }
        teacher.ScientificAchievements.Clear();

        if (request.ScientificAchievements != null)
        {
            foreach (var ach in request.ScientificAchievements)
            {
                teacher.ScientificAchievements.Add(new TeacherScientificAchievement
                {
                    Title = ach.Title,
                    Description = ach.Description,
                    AchievementDate = ach.AchievementDate
                });
            }
        }

        _unitOfWork.Repository<Teacher>().Update(teacher);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new TeacherDto
        {
            Id = teacher.Id,
            UserId = teacher.UserId,
            FirstName = teacher.FirstName,
            LastName = teacher.LastName,
            DateOfBirth = teacher.DateOfBirth,
            ScientificLevel = teacher.ScientificLevel,
            HireDate = teacher.HireDate,
            IsActive = teacher.IsActive,
            PhoneNumbers = teacher.PhoneNumbers.Select(p => p.PhoneNumber).ToList(),
            ScientificAchievements = teacher.ScientificAchievements.Select(a => new TeacherScientificAchievementDto
            {
                Title = a.Title,
                Description = a.Description,
                AchievementDate = a.AchievementDate
            }).ToList()
        };
    }
}
