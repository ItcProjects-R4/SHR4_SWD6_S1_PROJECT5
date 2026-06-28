using System;
using System.Threading;
using System.Threading.Tasks;
using HalaqaEduManager.Application.DTOs;
using HalaqaEduManager.Application.Exceptions;
using HalaqaEduManager.Application.Interfaces;
using HalaqaEduManager.Domain.Entities;
using HalaqaEduManager.Domain.Enums;
using MediatR;

namespace HalaqaEduManager.Application.Features.Students.Commands;

public record CreateStudentCommand(
    Guid? UserId,
    string FirstName,
    string LastName,
    DateOnly DateOfBirth,
    Gender Gender,
    int Level,
    DateOnly EnrollmentDate) : IRequest<StudentDto>;

public class CreateStudentCommandHandler : IRequestHandler<CreateStudentCommand, StudentDto>
{
    private readonly IUnitOfWork _unitOfWork;

    public CreateStudentCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<StudentDto> Handle(CreateStudentCommand request, CancellationToken cancellationToken)
    {
        if (request.UserId.HasValue)
        {
            var user = await _unitOfWork.Repository<ApplicationUser>().GetByIdAsync(request.UserId.Value, cancellationToken);
            if (user == null)
            {
                throw new NotFoundException("Linked user not found.");
            }

            var existingStudents = await _unitOfWork.Repository<Student>().GetAsync(s => s.UserId == request.UserId.Value, cancellationToken: cancellationToken);
            if (existingStudents.Any())
            {
                throw new BadRequestException("A student profile already exists for this user.");
            }
        }

        var student = new Student
        {
            UserId = request.UserId,
            FirstName = request.FirstName,
            LastName = request.LastName,
            DateOfBirth = request.DateOfBirth,
            Gender = request.Gender,
            Level = request.Level,
            EnrollmentDate = request.EnrollmentDate,
            IsActive = true
        };

        await _unitOfWork.Repository<Student>().AddAsync(student, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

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
            IsActive = student.IsActive
        };
    }
}
