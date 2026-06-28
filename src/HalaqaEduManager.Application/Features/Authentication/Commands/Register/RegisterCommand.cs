using HalaqaEduManager.Application.DTOs;
using HalaqaEduManager.Application.Exceptions;
using HalaqaEduManager.Application.Interfaces;
using HalaqaEduManager.Domain.Entities;
using MediatR;
using Microsoft.Extensions.Logging;

namespace HalaqaEduManager.Application.Features.Authentication.Commands.Register;

public record RegisterCommand(
    string FirstName,
    string LastName,
    string Email,
    string Password,
    string? PhoneNumber,
    string Role) : IRequest<AuthResponse>;

public class RegisterCommandHandler : IRequestHandler<RegisterCommand, AuthResponse>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IEmailService _emailService;
    private readonly ILogger<RegisterCommandHandler> _logger;

    public RegisterCommandHandler(
        IUnitOfWork unitOfWork,
        IPasswordHasher passwordHasher,
        IEmailService emailService,
        ILogger<RegisterCommandHandler> logger)
    {
        _unitOfWork = unitOfWork;
        _passwordHasher = passwordHasher;
        _emailService = emailService;
        _logger = logger;
    }

    public async Task<AuthResponse> Handle(RegisterCommand request, CancellationToken cancellationToken)
    {
        var existingUsers = await _unitOfWork.Repository<ApplicationUser>().GetAsync(
            predicate: u => u.Email == request.Email,
            cancellationToken: cancellationToken);

        if (existingUsers.Any())
        {
            throw new BadRequestException("Email is already registered.");
        }

        var roles = await _unitOfWork.Repository<Role>().GetAsync(
            predicate: r => r.Name == request.Role,
            cancellationToken: cancellationToken);

        var role = roles.FirstOrDefault();
        if (role == null)
        {
            throw new NotFoundException($"Role '{request.Role}' does not exist in the system.");
        }

        var hashedPassword = _passwordHasher.HashPassword(request.Password);
        
        var otp = new Random().Next(100000, 999999).ToString();
        _logger.LogInformation("================================================");
        _logger.LogInformation("REGISTRATION OTP FOR {Email}: {Otp}", request.Email, otp);
        _logger.LogInformation("================================================");

        var user = new ApplicationUser
        {
            FirstName = request.FirstName,
            LastName = request.LastName,
            Email = request.Email,
            PasswordHash = hashedPassword,
            PhoneNumber = request.PhoneNumber,
            IsActive = false,
            IsEmailVerified = false,
            VerificationOtp = otp,
            VerificationOtpExpiry = DateTime.UtcNow.AddMinutes(15)
        };

        var userRole = new UserRole
        {
            User = user,
            RoleId = role.Id
        };
        user.UserRoles.Add(userRole);

        await _unitOfWork.Repository<ApplicationUser>().AddAsync(user, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var emailSubject = "Confirm Your Email - HalaqaEduManager";
        var emailBody = $@"
            <div style='font-family: Arial, sans-serif; max-width: 600px; margin: 0 auto; padding: 20px; border: 1px solid #e0e0e0; border-radius: 8px;'>
                <h2 style='color: #2B6CB0; text-align: center;'>Welcome to HalaqaEduManager!</h2>
                <p>Thank you for registering. Please use the following One-Time Password (OTP) to verify your email address and activate your account:</p>
                <div style='text-align: center; margin: 30px 0;'>
                    <span style='font-size: 32px; font-weight: bold; color: #2D3748; background-color: #EDF2F7; padding: 10px 20px; border-radius: 4px; letter-spacing: 2px;'>{otp}</span>
                </div>
                <p style='color: #718096; font-size: 14px;'>This OTP is valid for 15 minutes. If you did not request this registration, please ignore this email.</p>
            </div>";

        try
        {
            await _emailService.SendEmailAsync(user.Email, emailSubject, emailBody);
        }
        catch
        {
            // Logging can be done but we don't block registration save if email service fails,
            // or we could throw. It's safer to throw so the user knows they need to request again or resend.
            throw new BadRequestException("User registered but failed to send verification email. Please try resending OTP.");
        }

        return new AuthResponse
        {
            UserId = user.Id,
            FirstName = user.FirstName,
            LastName = user.LastName,
            Email = user.Email,
            Token = "", // Client needs to verify email first to get the token
            Roles = new List<string> { role.Name }
        };
    }
}
