using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using HalaqaEduManager.Application.DTOs;
using HalaqaEduManager.Application.Exceptions;
using HalaqaEduManager.Application.Interfaces;
using HalaqaEduManager.Domain.Entities;
using MediatR;

namespace HalaqaEduManager.Application.Features.Authentication.Commands.VerifyEmail;

public record VerifyEmailCommand(string Email, string Otp) : IRequest<AuthResponse>;

public class VerifyEmailCommandHandler : IRequestHandler<VerifyEmailCommand, AuthResponse>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IJwtTokenGenerator _jwtTokenGenerator;

    public VerifyEmailCommandHandler(
        IUnitOfWork unitOfWork,
        IJwtTokenGenerator jwtTokenGenerator)
    {
        _unitOfWork = unitOfWork;
        _jwtTokenGenerator = jwtTokenGenerator;
    }

    public async Task<AuthResponse> Handle(VerifyEmailCommand request, CancellationToken cancellationToken)
    {
        var users = await _unitOfWork.Repository<ApplicationUser>().GetAsync(
            predicate: u => u.Email == request.Email,
            includeString: "UserRoles.Role",
            cancellationToken: cancellationToken);

        var user = users.FirstOrDefault();
        if (user == null)
        {
            throw new NotFoundException("User not found.");
        }

        if (user.IsEmailVerified)
        {
            throw new BadRequestException("Email is already verified.");
        }

        if (user.VerificationOtp != request.Otp)
        {
            throw new BadRequestException("Invalid verification OTP.");
        }

        if (user.VerificationOtpExpiry < DateTime.UtcNow)
        {
            throw new BadRequestException("Verification OTP has expired.");
        }

        user.IsEmailVerified = true;
        user.IsActive = true;
        user.VerificationOtp = null;
        user.VerificationOtpExpiry = null;

        _unitOfWork.Repository<ApplicationUser>().Update(user);

        var isStudent = user.UserRoles.Any(ur => ur.Role.Name == "Student");
        if (isStudent)
        {
            var studentRepo = _unitOfWork.Repository<Student>();
            var existingStudents = await studentRepo.GetAsync(
                predicate: s => s.UserId == user.Id,
                cancellationToken: cancellationToken);

            if (!existingStudents.Any())
            {
                var newStudent = new Student
                {
                    UserId = user.Id,
                    FirstName = user.FirstName,
                    LastName = user.LastName,
                    DateOfBirth = new DateOnly(2010, 1, 1),
                    Gender = HalaqaEduManager.Domain.Enums.Gender.Male,
                    Level = 1,
                    EnrollmentDate = DateOnly.FromDateTime(DateTime.UtcNow),
                    IsActive = true
                };
                await studentRepo.AddAsync(newStudent, cancellationToken);
            }
        }

        var isTeacher = user.UserRoles.Any(ur => ur.Role.Name == "Teacher");
        if (isTeacher)
        {
            var teacherRepo = _unitOfWork.Repository<Teacher>();
            var existingTeachers = await teacherRepo.GetAsync(
                predicate: t => t.UserId == user.Id,
                cancellationToken: cancellationToken);

            if (!existingTeachers.Any())
            {
                var newTeacher = new Teacher
                {
                    UserId = user.Id,
                    FirstName = user.FirstName,
                    LastName = user.LastName,
                    DateOfBirth = new DateOnly(1990, 1, 1),
                    ScientificLevel = "غير محدد",
                    HireDate = DateOnly.FromDateTime(DateTime.UtcNow),
                    IsActive = true
                };
                await teacherRepo.AddAsync(newTeacher, cancellationToken);
            }
        }

        var isGuardian = user.UserRoles.Any(ur => ur.Role.Name == "Guardian");
        if (isGuardian)
        {
            var guardianRepo = _unitOfWork.Repository<Guardian>();
            var existingGuardians = await guardianRepo.GetAsync(
                predicate: g => g.UserId == user.Id,
                cancellationToken: cancellationToken);

            if (!existingGuardians.Any())
            {
                var newGuardian = new Guardian
                {
                    UserId = user.Id,
                    FirstName = user.FirstName,
                    LastName = user.LastName,
                    DateOfBirth = new DateOnly(1985, 1, 1),
                    IsActive = true
                };
                await guardianRepo.AddAsync(newGuardian, cancellationToken);
            }
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var token = _jwtTokenGenerator.GenerateToken(user);

        return new AuthResponse
        {
            UserId = user.Id,
            FirstName = user.FirstName,
            LastName = user.LastName,
            Email = user.Email,
            Token = token,
            Roles = user.UserRoles.Select(ur => ur.Role.Name).ToList()
        };
    }
}
