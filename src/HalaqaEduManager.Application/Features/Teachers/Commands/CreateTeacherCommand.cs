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

public record CreateTeacherCommand(
    Guid? UserId,
    string FirstName,
    string LastName,
    DateOnly DateOfBirth,
    string ScientificLevel,
    DateOnly HireDate,
    List<string> PhoneNumbers,
    List<TeacherScientificAchievementDto> ScientificAchievements) : IRequest<TeacherDto>;

public class CreateTeacherCommandHandler : IRequestHandler<CreateTeacherCommand, TeacherDto>
{
    private readonly IUnitOfWork _unitOfWork;

    public CreateTeacherCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<TeacherDto> Handle(CreateTeacherCommand request, CancellationToken cancellationToken)
    {
        if (request.UserId.HasValue)
        {
            var user = await _unitOfWork.Repository<ApplicationUser>().GetByIdAsync(request.UserId.Value, cancellationToken);
            if (user == null)
            {
                throw new NotFoundException("Linked user not found.");
            }

            var existingTeachers = await _unitOfWork.Repository<Teacher>().GetAsync(t => t.UserId == request.UserId.Value, cancellationToken: cancellationToken);
            if (existingTeachers.Any())
            {
                throw new BadRequestException("A teacher profile already exists for this user.");
            }
        }

        var teacher = new Teacher
        {
            UserId = request.UserId,
            FirstName = request.FirstName,
            LastName = request.LastName,
            DateOfBirth = request.DateOfBirth,
            ScientificLevel = request.ScientificLevel,
            HireDate = request.HireDate,
            IsActive = true
        };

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

        await _unitOfWork.Repository<Teacher>().AddAsync(teacher, cancellationToken);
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
