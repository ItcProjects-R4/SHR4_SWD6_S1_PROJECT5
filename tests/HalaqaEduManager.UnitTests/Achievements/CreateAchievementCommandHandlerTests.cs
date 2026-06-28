using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;
using HalaqaEduManager.Application.DTOs;
using HalaqaEduManager.Application.Exceptions;
using HalaqaEduManager.Application.Features.Achievements.Commands;
using HalaqaEduManager.Application.Interfaces;
using HalaqaEduManager.Domain.Entities;
using HalaqaEduManager.Domain.Enums;
using Moq;
using Xunit;

namespace HalaqaEduManager.UnitTests.Achievements;

public class CreateAchievementCommandHandlerTests
{
    private readonly Mock<IUnitOfWork> _mockUnitOfWork;
    private readonly Mock<IGenericRepository<Student>> _mockStudentRepo;
    private readonly Mock<IGenericRepository<StudentAchievement>> _mockAchievementRepo;
    private readonly Mock<IGenericRepository<StudentGuardian>> _mockStudentGuardianRepo;
    private readonly Mock<IGenericRepository<Notification>> _mockNotificationRepo;
    private readonly Mock<ICurrentUserService> _mockCurrentUserService;
    private readonly CreateAchievementCommandHandler _handler;

    public CreateAchievementCommandHandlerTests()
    {
        _mockUnitOfWork = new Mock<IUnitOfWork>();
        _mockStudentRepo = new Mock<IGenericRepository<Student>>();
        _mockAchievementRepo = new Mock<IGenericRepository<StudentAchievement>>();
        _mockStudentGuardianRepo = new Mock<IGenericRepository<StudentGuardian>>();
        _mockNotificationRepo = new Mock<IGenericRepository<Notification>>();
        _mockCurrentUserService = new Mock<ICurrentUserService>();

        // Setup Repository<T>() calls
        _mockUnitOfWork.Setup(u => u.Repository<Student>()).Returns(_mockStudentRepo.Object);
        _mockUnitOfWork.Setup(u => u.Repository<StudentAchievement>()).Returns(_mockAchievementRepo.Object);
        _mockUnitOfWork.Setup(u => u.Repository<StudentGuardian>()).Returns(_mockStudentGuardianRepo.Object);
        _mockUnitOfWork.Setup(u => u.Repository<Notification>()).Returns(_mockNotificationRepo.Object);

        // Setup CurrentUserService roles
        _mockCurrentUserService.Setup(s => s.HasRole("Admin")).Returns(true);
        _mockCurrentUserService.Setup(s => s.HasRole("Teacher")).Returns(false);

        _handler = new CreateAchievementCommandHandler(_mockUnitOfWork.Object, _mockCurrentUserService.Object);
    }

    [Fact]
    public async Task Handle_WithValidRequest_ShouldCreateAchievementAndReturnDto()
    {
        // Arrange
        var studentId = Guid.NewGuid();
        var student = new Student
        {
            Id = studentId,
            FirstName = "Ahmad",
            LastName = "Ali",
            DateOfBirth = new DateOnly(2010, 1, 1),
            Gender = Gender.Male,
            Level = 1,
            EnrollmentDate = new DateOnly(2025, 1, 1),
            UserId = Guid.NewGuid()
        };

        _mockStudentRepo.Setup(r => r.GetByIdAsync(studentId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(student);

        _mockAchievementRepo.Setup(r => r.AddAsync(It.IsAny<StudentAchievement>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((StudentAchievement a, CancellationToken c) => a);

        _mockStudentGuardianRepo.Setup(r => r.GetAsync(
            It.IsAny<Expression<Func<StudentGuardian, bool>>>(),
            It.IsAny<Func<IQueryable<StudentGuardian>, IOrderedQueryable<StudentGuardian>>>(),
            It.IsAny<string>(),
            It.IsAny<bool>(),
            It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<StudentGuardian>());

        _mockNotificationRepo.Setup(r => r.AddAsync(It.IsAny<Notification>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Notification n, CancellationToken c) => n);

        var command = new CreateAchievementCommand(
            StudentId: studentId,
            AchievementType: AchievementType.JuzCompletion,
            Description: "Excellent recitation and speed",
            DateAwarded: new DateOnly(2026, 6, 20),
            Notes: "Some extra notes"
        );

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(command.Description, result.Description);
        Assert.Equal(command.AchievementType, result.AchievementType);
        Assert.Equal(command.DateAwarded, result.DateAwarded);
        Assert.Equal("Ahmad Ali", result.StudentName);

        _mockAchievementRepo.Verify(r => r.AddAsync(It.IsAny<StudentAchievement>(), It.IsAny<CancellationToken>()), Times.Once);
        _mockNotificationRepo.Verify(r => r.AddAsync(It.IsAny<Notification>(), It.IsAny<CancellationToken>()), Times.Once);
        _mockUnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_WithInvalidStudentId_ShouldThrowNotFoundException()
    {
        // Arrange
        var studentId = Guid.NewGuid();
        _mockStudentRepo.Setup(r => r.GetByIdAsync(studentId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Student?)null);

        var command = new CreateAchievementCommand(
            StudentId: studentId,
            AchievementType: AchievementType.JuzCompletion,
            Description: "Excellent recitation and speed",
            DateAwarded: new DateOnly(2026, 6, 20),
            Notes: null
        );

        // Act & Assert
        await Assert.ThrowsAsync<NotFoundException>(() => _handler.Handle(command, CancellationToken.None));

        _mockAchievementRepo.Verify(r => r.AddAsync(It.IsAny<StudentAchievement>(), It.IsAny<CancellationToken>()), Times.Never);
        _mockUnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }
}
