using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using HalaqaEduManager.Application.Exceptions;
using HalaqaEduManager.Application.Interfaces;
using HalaqaEduManager.Domain.Entities;
using MediatR;

namespace HalaqaEduManager.Application.Features.Authentication.Commands.ResetPassword;

public record ResetPasswordCommand(string Email, string Otp, string NewPassword) : IRequest<bool>;

public class ResetPasswordCommandHandler : IRequestHandler<ResetPasswordCommand, bool>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IPasswordHasher _passwordHasher;

    public ResetPasswordCommandHandler(
        IUnitOfWork unitOfWork,
        IPasswordHasher passwordHasher)
    {
        _unitOfWork = unitOfWork;
        _passwordHasher = passwordHasher;
    }

    public async Task<bool> Handle(ResetPasswordCommand request, CancellationToken cancellationToken)
    {
        var users = await _unitOfWork.Repository<ApplicationUser>().GetAsync(
            predicate: u => u.Email == request.Email,
            cancellationToken: cancellationToken);

        var user = users.FirstOrDefault();
        if (user == null)
        {
            throw new NotFoundException("User not found.");
        }

        if (user.ResetPasswordOtp != request.Otp)
        {
            throw new BadRequestException("Invalid password reset OTP.");
        }

        if (user.ResetPasswordOtpExpiry < DateTime.UtcNow)
        {
            throw new BadRequestException("Password reset OTP has expired.");
        }

        var hashedPassword = _passwordHasher.HashPassword(request.NewPassword);
        user.PasswordHash = hashedPassword;
        user.ResetPasswordOtp = null;
        user.ResetPasswordOtpExpiry = null;

        // If the user's email was not verified before resetting the password, verify it now
        if (!user.IsEmailVerified)
        {
            user.IsEmailVerified = true;
            user.IsActive = true;
        }

        _unitOfWork.Repository<ApplicationUser>().Update(user);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return true;
    }
}
