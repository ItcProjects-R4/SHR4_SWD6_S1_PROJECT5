using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;
using HalaqaEduManager.Application.Features.Authentication.Commands.VerifyEmail;
using HalaqaEduManager.Application.Features.Authentication.Commands.ResetPassword;
using HalaqaEduManager.Application.Interfaces;
using HalaqaEduManager.Domain.Entities;
using Moq;
using Xunit;

namespace HalaqaEduManager.UnitTests.Authentication;

public class AuthenticationTests
{
    private readonly Mock<IUnitOfWork> _mockUnitOfWork;
    private readonly Mock<IGenericRepository<ApplicationUser>> _mockUserRepo;
    private readonly Mock<IJwtTokenGenerator> _mockTokenGen;
    private readonly Mock<IPasswordHasher> _mockHasher;

    public AuthenticationTests()
    {
        _mockUnitOfWork = new Mock<IUnitOfWork>();
        _mockUserRepo = new Mock<IGenericRepository<ApplicationUser>>();
        _mockTokenGen = new Mock<IJwtTokenGenerator>();
        _mockHasher = new Mock<IPasswordHasher>();

        _mockUnitOfWork.Setup(u => u.Repository<ApplicationUser>()).Returns(_mockUserRepo.Object);
    }

    [Fact]
    public async Task VerifyEmail_WithValidOtp_ShouldVerifyEmailAndActivateUser()
    {
        // Arrange
        var user = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            Email = "test@example.com",
            IsEmailVerified = false,
            IsActive = false,
            VerificationOtp = "123456",
            VerificationOtpExpiry = DateTime.UtcNow.AddMinutes(10)
        };

        _mockUserRepo.Setup(r => r.GetAsync(
            It.IsAny<Expression<Func<ApplicationUser, bool>>>(),
            It.IsAny<Func<IQueryable<ApplicationUser>, IOrderedQueryable<ApplicationUser>>>(),
            It.IsAny<string>(),
            It.IsAny<bool>(),
            It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<ApplicationUser> { user });

        _mockTokenGen.Setup(g => g.GenerateToken(It.IsAny<ApplicationUser>())).Returns("mock_token");

        var command = new VerifyEmailCommand("test@example.com", "123456");
        var handler = new VerifyEmailCommandHandler(_mockUnitOfWork.Object, _mockTokenGen.Object);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.NotNull(result);
        Assert.True(user.IsEmailVerified);
        Assert.True(user.IsActive);
        Assert.Null(user.VerificationOtp);
        Assert.Equal("mock_token", result.Token);

        _mockUserRepo.Verify(r => r.Update(user), Times.Once);
        _mockUnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task ResetPassword_WithValidOtp_ShouldUpdatePassword()
    {
        // Arrange
        var user = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            Email = "test@example.com",
            PasswordHash = "old_hash",
            ResetPasswordOtp = "654321",
            ResetPasswordOtpExpiry = DateTime.UtcNow.AddMinutes(10)
        };

        _mockUserRepo.Setup(r => r.GetAsync(
            It.IsAny<Expression<Func<ApplicationUser, bool>>>(),
            It.IsAny<Func<IQueryable<ApplicationUser>, IOrderedQueryable<ApplicationUser>>>(),
            It.IsAny<string>(),
            It.IsAny<bool>(),
            It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<ApplicationUser> { user });

        _mockHasher.Setup(h => h.HashPassword("new_password")).Returns("new_hash");

        var command = new ResetPasswordCommand("test@example.com", "654321", "new_password");
        var handler = new ResetPasswordCommandHandler(_mockUnitOfWork.Object, _mockHasher.Object);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.True(result);
        Assert.Equal("new_hash", user.PasswordHash);
        Assert.Null(user.ResetPasswordOtp);

        _mockUserRepo.Verify(r => r.Update(user), Times.Once);
        _mockUnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }
}
