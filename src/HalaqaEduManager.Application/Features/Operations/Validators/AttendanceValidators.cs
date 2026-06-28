using FluentValidation;
using HalaqaEduManager.Application.Features.Operations.Commands;
using HalaqaEduManager.Domain.Enums;

namespace HalaqaEduManager.Application.Features.Operations.Validators;

public class RecordAttendanceCommandValidator : AbstractValidator<RecordAttendanceCommand>
{
    public RecordAttendanceCommandValidator()
    {
        RuleFor(x => x.HalaqaId)
            .NotEmpty().WithMessage("Halaqa ID is required.");

        RuleFor(x => x.AttendanceDate)
            .NotEmpty().WithMessage("Attendance date is required.")
            .LessThanOrEqualTo(DateOnly.FromDateTime(DateTime.UtcNow)).WithMessage("Attendance date cannot be in the future.");

        RuleFor(x => x.RecordedByTeacherId)
            .NotEmpty().WithMessage("Teacher ID is required.");

        RuleFor(x => x.Students)
            .NotEmpty().WithMessage("At least one student is required.")
            .Must(students => students.Count > 0).WithMessage("At least one student is required.");

        RuleForEach(x => x.Students).ChildRules(student =>
        {
            student.RuleFor(s => s.StudentId)
                .NotEmpty().WithMessage("Student ID is required.");

            student.RuleFor(s => s.Status)
                .IsInEnum().WithMessage("Invalid attendance status.");

            student.RuleFor(s => s.Notes)
                .MaximumLength(500).WithMessage("Notes cannot exceed 500 characters.");
        });
    }
}

public class StudentAttendanceInputValidator : AbstractValidator<StudentAttendanceInput>
{
    public StudentAttendanceInputValidator()
    {
        RuleFor(x => x.StudentId)
            .NotEmpty().WithMessage("Student ID is required.");

        RuleFor(x => x.Status)
            .IsInEnum().WithMessage("Invalid attendance status.");

        RuleFor(x => x.Notes)
            .MaximumLength(500).WithMessage("Notes cannot exceed 500 characters.");
    }
}
