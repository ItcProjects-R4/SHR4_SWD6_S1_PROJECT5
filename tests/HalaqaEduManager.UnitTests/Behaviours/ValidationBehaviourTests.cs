using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentValidation;
using FluentValidation.Results;
using HalaqaEduManager.Application.Behaviours;
using MediatR;
using Moq;
using Xunit;
using ValidationException = HalaqaEduManager.Application.Exceptions.ValidationException;

namespace HalaqaEduManager.UnitTests.Behaviours;

public class ValidationBehaviourTests
{
    public record DummyRequest(string Name) : IRequest<string>;

    [Fact]
    public async Task Handle_WithNoValidators_ShouldCallNextDelegate()
    {
        // Arrange
        var validators = new List<IValidator<DummyRequest>>();
        var behaviour = new ValidationBehaviour<DummyRequest, string>(validators);
        var request = new DummyRequest("Test");
        
        bool nextCalled = false;
        RequestHandlerDelegate<string> next = (cancellationToken) =>
        {
            nextCalled = true;
            return Task.FromResult("Success");
        };

        // Act
        var result = await behaviour.Handle(request, next, CancellationToken.None);

        // Assert
        Assert.Equal("Success", result);
        Assert.True(nextCalled);
    }

    [Fact]
    public async Task Handle_WithValidRequest_ShouldCallNextDelegate()
    {
        // Arrange
        var validatorMock = new Mock<IValidator<DummyRequest>>();
        validatorMock.Setup(v => v.ValidateAsync(It.IsAny<ValidationContext<DummyRequest>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ValidationResult()); // No errors

        var validators = new List<IValidator<DummyRequest>> { validatorMock.Object };
        var behaviour = new ValidationBehaviour<DummyRequest, string>(validators);
        var request = new DummyRequest("ValidName");
        
        bool nextCalled = false;
        RequestHandlerDelegate<string> next = (cancellationToken) =>
        {
            nextCalled = true;
            return Task.FromResult("Success");
        };

        // Act
        var result = await behaviour.Handle(request, next, CancellationToken.None);

        // Assert
        Assert.Equal("Success", result);
        Assert.True(nextCalled);
    }

    [Fact]
    public async Task Handle_WithValidationFailures_ShouldThrowValidationException()
    {
        // Arrange
        var validatorMock = new Mock<IValidator<DummyRequest>>();
        var failures = new List<ValidationFailure>
        {
            new ValidationFailure("Name", "Name is required.")
        };
        validatorMock.Setup(v => v.ValidateAsync(It.IsAny<ValidationContext<DummyRequest>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ValidationResult(failures));

        var validators = new List<IValidator<DummyRequest>> { validatorMock.Object };
        var behaviour = new ValidationBehaviour<DummyRequest, string>(validators);
        var request = new DummyRequest("");
        
        bool nextCalled = false;
        RequestHandlerDelegate<string> next = (cancellationToken) =>
        {
            nextCalled = true;
            return Task.FromResult("Success");
        };

        // Act & Assert
        var exception = await Assert.ThrowsAsync<ValidationException>(() =>
            behaviour.Handle(request, next, CancellationToken.None));

        Assert.Contains("Name", exception.Errors.Keys);
        Assert.Equal("Name is required.", exception.Errors["Name"].First());
        Assert.False(nextCalled);
    }
}
