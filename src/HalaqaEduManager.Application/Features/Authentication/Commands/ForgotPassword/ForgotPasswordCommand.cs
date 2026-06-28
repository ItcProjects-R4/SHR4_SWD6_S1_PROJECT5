using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using HalaqaEduManager.Application.Exceptions;
using HalaqaEduManager.Application.Interfaces;
using HalaqaEduManager.Domain.Entities;
using MediatR;

using Microsoft.Extensions.Logging;

namespace HalaqaEduManager.Application.Features.Authentication.Commands.ForgotPassword;

public record ForgotPasswordCommand(string Email) : IRequest<bool>;

public class ForgotPasswordCommandHandler : IRequestHandler<ForgotPasswordCommand, bool>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IEmailService _emailService;
    private readonly ILogger<ForgotPasswordCommandHandler> _logger;

    public ForgotPasswordCommandHandler(
        IUnitOfWork unitOfWork,
        IEmailService emailService,
        ILogger<ForgotPasswordCommandHandler> logger)
    {
        _unitOfWork = unitOfWork;
        _emailService = emailService;
        _logger = logger;
    }

    public async Task<bool> Handle(ForgotPasswordCommand request, CancellationToken cancellationToken)
    {
        var users = await _unitOfWork.Repository<ApplicationUser>().GetAsync(
            predicate: u => u.Email == request.Email,
            cancellationToken: cancellationToken);

        var user = users.FirstOrDefault();
        if (user == null)
        {
            throw new NotFoundException("User with this email does not exist.");
        }

        var otp = new Random().Next(100000, 999999).ToString();
        _logger.LogInformation("================================================");
        _logger.LogInformation("FORGOT PASSWORD OTP FOR {Email}: {Otp}", request.Email, otp);
        _logger.LogInformation("================================================");
        user.ResetPasswordOtp = otp;
        user.ResetPasswordOtpExpiry = DateTime.UtcNow.AddMinutes(15);

        _unitOfWork.Repository<ApplicationUser>().Update(user);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var emailSubject = "Reset Your Password - HalaqaEduManager";
        var emailBody = $@"
            <div style='font-family: Arial, sans-serif; max-width: 600px; margin: 0 auto; padding: 20px; border: 1px solid #e0e0e0; border-radius: 8px;'>
                <h2 style='color: #E53E3E; text-align: center;'>Reset Password Request</h2>
                <p>We received a request to reset your password. Please use the following One-Time Password (OTP) to reset your password:</p>
                <div style='text-align: center; margin: 30px 0;'>
                    <span style='font-size: 32px; font-weight: bold; color: #2D3748; background-color: #FED7D7; padding: 10px 20px; border-radius: 4px; letter-spacing: 2px;'>{otp}</span>
                </div>
                <p style='color: #718096; font-size: 14px;'>This OTP is valid for 15 minutes. If you did not request a password reset, please ignore this email and secure your account.</p>
            </div>";

        try
        {
            await _emailService.SendEmailAsync(user.Email, emailSubject, emailBody);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to send password reset email to {Email}", request.Email);
            throw new BadRequestException("Failed to send password reset email. Please try again later.");
        }

        return true;
    }
}
