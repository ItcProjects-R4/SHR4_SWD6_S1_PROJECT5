using System;
using System.Threading;
using System.Threading.Tasks;
using HalaqaEduManager.Application.DTOs;
using HalaqaEduManager.Application.Exceptions;
using HalaqaEduManager.Application.Features.Notifications.Commands;
using HalaqaEduManager.Application.Interfaces;
using HalaqaEduManager.Domain.Entities;
using HalaqaEduManager.Domain.Enums;
using Moq;
using Xunit;

namespace HalaqaEduManager.UnitTests.Notifications;

public class SendNotificationCommandHandlerTests
{
    private readonly Mock<IUnitOfWork> _mockUnitOfWork;
    private readonly Mock<IGenericRepository<ApplicationUser>> _mockUserRepo;
    private readonly Mock<IGenericRepository<Notification>> _mockNotificationRepo;
    private readonly SendNotificationCommandHandler _handler;

    public SendNotificationCommandHandlerTests()
    {
        _mockUnitOfWork = new Mock<IUnitOfWork>();
        _mockUserRepo = new Mock<IGenericRepository<ApplicationUser>>();
        _mockNotificationRepo = new Mock<IGenericRepository<Notification>>();

        _mockUnitOfWork.Setup(u => u.Repository<ApplicationUser>()).Returns(_mockUserRepo.Object);
        _mockUnitOfWork.Setup(u => u.Repository<Notification>()).Returns(_mockNotificationRepo.Object);

        _handler = new SendNotificationCommandHandler(_mockUnitOfWork.Object);
    }

    [Fact]
    public async Task Handle_WithValidRequest_ShouldCreateNotificationAndReturnDto()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var user = new ApplicationUser
        {
            Id = userId,
            FirstName = "Said",
            LastName = "Waleed",
            Email = "said@halaqa.edu",
            PasswordHash = "hash"
        };

        _mockUserRepo.Setup(r => r.GetByIdAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);

        _mockNotificationRepo.Setup(r => r.AddAsync(It.IsAny<Notification>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Notification n, CancellationToken c) => n);

        var command = new SendNotificationCommand(
            UserId: userId,
            Title: "Absence Warning",
            Message: "You were absent from today's Halaqa session.",
            Type: NotificationType.AbsenceAlert
        );

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(command.Title, result.Title);
        Assert.Equal(command.Message, result.Message);
        Assert.Equal(command.Type, result.Type);
        Assert.False(result.IsRead);
        Assert.Null(result.ReadAt);

        _mockNotificationRepo.Verify(r => r.AddAsync(It.IsAny<Notification>(), It.IsAny<CancellationToken>()), Times.Once);
        _mockUnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_WithInvalidUserId_ShouldThrowNotFoundException()
    {
        // Arrange
        var userId = Guid.NewGuid();
        _mockUserRepo.Setup(r => r.GetByIdAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((ApplicationUser?)null);

        var command = new SendNotificationCommand(
            UserId: userId,
            Title: "Absence Warning",
            Message: "You were absent from today's Halaqa session.",
            Type: NotificationType.AbsenceAlert
        );

        // Act & Assert
        await Assert.ThrowsAsync<NotFoundException>(() => _handler.Handle(command, CancellationToken.None));

        _mockNotificationRepo.Verify(r => r.AddAsync(It.IsAny<Notification>(), It.IsAny<CancellationToken>()), Times.Never);
        _mockUnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }
}
