using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using HalaqaEduManager.Application.Exceptions;
using HalaqaEduManager.Application.Interfaces;
using HalaqaEduManager.Domain.Entities;
using MediatR;

using Microsoft.Extensions.Logging;

namespace HalaqaEduManager.Application.Features.Authentication.Commands.ResendOtp;

public record ResendOtpCommand(string Email) : IRequest<bool>;

public class ResendOtpCommandHandler : IRequestHandler<ResendOtpCommand, bool>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IEmailService _emailService;
    private readonly ILogger<ResendOtpCommandHandler> _logger;

    public ResendOtpCommandHandler(
        IUnitOfWork unitOfWork,
        IEmailService emailService,
        ILogger<ResendOtpCommandHandler> logger)
    {
        _unitOfWork = unitOfWork;
        _emailService = emailService;
        _logger = logger;
    }

    public async Task<bool> Handle(ResendOtpCommand request, CancellationToken cancellationToken)
    {
        var users = await _unitOfWork.Repository<ApplicationUser>().GetAsync(
            predicate: u => u.Email == request.Email,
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

        var otp = new Random().Next(100000, 999999).ToString();
        _logger.LogInformation("================================================");
        _logger.LogInformation("RESENT OTP FOR {Email}: {Otp}", request.Email, otp);
        _logger.LogInformation("================================================");
        user.VerificationOtp = otp;
        user.VerificationOtpExpiry = DateTime.UtcNow.AddMinutes(15);

        _unitOfWork.Repository<ApplicationUser>().Update(user);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var emailSubject = "Confirm Your Email - HalaqaEduManager";
        var emailBody = $@"
            <div style='font-family: Arial, sans-serif; max-width: 600px; margin: 0 auto; padding: 20px; border: 1px solid #e0e0e0; border-radius: 8px;'>
                <h2 style='color: #2B6CB0; text-align: center;'>Welcome to HalaqaEduManager!</h2>
                <p>Please use the following new One-Time Password (OTP) to verify your email address and activate your account:</p>
                <div style='text-align: center; margin: 30px 0;'>
                    <span style='font-size: 32px; font-weight: bold; color: #2D3748; background-color: #EDF2F7; padding: 10px 20px; border-radius: 4px; letter-spacing: 2px;'>{otp}</span>
                </div>
                <p style='color: #718096; font-size: 14px;'>This OTP is valid for 15 minutes. If you did not request this OTP, please ignore this email.</p>
            </div>";

        try
        {
            await _emailService.SendEmailAsync(user.Email, emailSubject, emailBody);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to resend OTP email to {Email}", request.Email);
            throw new BadRequestException("Failed to send verification email. Please try again later.");
        }

        return true;
    }
}
