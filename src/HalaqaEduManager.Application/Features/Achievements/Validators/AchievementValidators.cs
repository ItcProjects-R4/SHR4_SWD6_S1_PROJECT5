using FluentValidation;
using HalaqaEduManager.Application.Features.Achievements.Commands;

namespace HalaqaEduManager.Application.Features.Achievements.Validators;

public class CreateAchievementCommandValidator : AbstractValidator<CreateAchievementCommand>
{
    public CreateAchievementCommandValidator()
    {
        RuleFor(x => x.StudentId)
            .NotEmpty().WithMessage("Student ID is required.");

        RuleFor(x => x.Description)
            .NotEmpty().WithMessage("Description is required.")
            .MaximumLength(1000).WithMessage("Description must not exceed 1000 characters.");

        RuleFor(x => x.AchievementType)
            .IsInEnum().WithMessage("Invalid achievement type.");

        RuleFor(x => x.DateAwarded)
            .NotEmpty().WithMessage("Date awarded is required.");

        RuleFor(x => x.Notes)
            .MaximumLength(1000).WithMessage("Notes must not exceed 1000 characters.");
    }
}

public class UpdateAchievementCommandValidator : AbstractValidator<UpdateAchievementCommand>
{
    public UpdateAchievementCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("Achievement ID is required.");

        RuleFor(x => x.StudentId)
            .NotEmpty().WithMessage("Student ID is required.");

        RuleFor(x => x.Description)
            .NotEmpty().WithMessage("Description is required.")
            .MaximumLength(1000).WithMessage("Description must not exceed 1000 characters.");

        RuleFor(x => x.AchievementType)
            .IsInEnum().WithMessage("Invalid achievement type.");

        RuleFor(x => x.DateAwarded)
            .NotEmpty().WithMessage("Date awarded is required.");

        RuleFor(x => x.Notes)
            .MaximumLength(1000).WithMessage("Notes must not exceed 1000 characters.");
    }
}
