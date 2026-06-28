using FluentValidation;
using HalaqaEduManager.Application.Features.Operations.Commands;
using HalaqaEduManager.Domain.Enums;

namespace HalaqaEduManager.Application.Features.Operations.Validators;

public class RecordRecitationCommandValidator : AbstractValidator<RecordRecitationCommand>
{
    public RecordRecitationCommandValidator()
    {
        RuleFor(x => x.StudentId)
            .NotEmpty().WithMessage("Student ID is required.");

        RuleFor(x => x.TeacherId)
            .NotEmpty().WithMessage("Teacher ID is required.");

        RuleFor(x => x.StartingSurahId)
            .NotEmpty().WithMessage("Starting Surah ID is required.");

        RuleFor(x => x.EndingSurahId)
            .NotEmpty().WithMessage("Ending Surah ID is required.");

        RuleFor(x => x.RecitationDate)
            .NotEmpty().WithMessage("Recitation date is required.")
            .LessThanOrEqualTo(DateTime.UtcNow).WithMessage("Recitation date cannot be in the future.");

        RuleFor(x => x.Type)
            .IsInEnum().WithMessage("Invalid recitation type.");

        RuleFor(x => x.StartingAyah)
            .GreaterThan(0).WithMessage("Starting Ayah must be greater than 0.");

        RuleFor(x => x.EndingAyah)
            .GreaterThanOrEqualTo(x => x.StartingAyah).WithMessage("Ending Ayah must be greater than or equal to Starting Ayah.");

        RuleFor(x => x.Grade)
            .InclusiveBetween(0, 100).WithMessage("Grade must be between 0 and 100.");

        RuleFor(x => x.Notes)
            .MaximumLength(1000).WithMessage("Notes cannot exceed 1000 characters.");
    }
}
