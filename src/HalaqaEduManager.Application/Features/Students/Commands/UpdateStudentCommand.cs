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

public record UpdateStudentCommand(
    Guid Id,
    Guid? UserId,
    string FirstName,
    string LastName,
    DateOnly DateOfBirth,
    Gender Gender,
    int Level,
    DateOnly EnrollmentDate,
    bool IsActive) : IRequest<StudentDto>;

public class UpdateStudentCommandHandler : IRequestHandler<UpdateStudentCommand, StudentDto>
{
    private readonly IUnitOfWork _unitOfWork;

    public UpdateStudentCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<StudentDto> Handle(UpdateStudentCommand request, CancellationToken cancellationToken)
    {
        var student = await _unitOfWork.Repository<Student>().GetByIdAsync(request.Id, cancellationToken);
        if (student == null)
        {
            throw new NotFoundException("Student not found.");
        }

        if (request.UserId.HasValue && request.UserId != student.UserId)
        {
            var user = await _unitOfWork.Repository<ApplicationUser>().GetByIdAsync(request.UserId.Value, cancellationToken);
            if (user == null)
            {
                throw new NotFoundException("Linked user not found.");
            }

            var existingStudents = await _unitOfWork.Repository<Student>().GetAsync(s => s.UserId == request.UserId.Value && s.Id != student.Id, cancellationToken: cancellationToken);
            if (existingStudents.Any())
            {
                throw new BadRequestException("A student profile already exists for this user.");
            }
        }

        student.UserId = request.UserId;
        student.FirstName = request.FirstName;
        student.LastName = request.LastName;
        student.DateOfBirth = request.DateOfBirth;
        student.Gender = request.Gender;
        student.Level = request.Level;
        student.EnrollmentDate = request.EnrollmentDate;
        student.IsActive = request.IsActive;

        _unitOfWork.Repository<Student>().Update(student);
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
