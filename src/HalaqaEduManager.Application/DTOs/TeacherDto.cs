using System;
using System.Collections.Generic;

namespace HalaqaEduManager.Application.DTOs;

public class TeacherDto
{
    public Guid Id { get; set; }
    public Guid? UserId { get; set; }
    public string FirstName { get; set; } = default!;
    public string LastName { get; set; } = default!;
    public DateOnly DateOfBirth { get; set; }
    public string ScientificLevel { get; set; } = default!;
    public DateOnly HireDate { get; set; }
    public bool IsActive { get; set; }
    public List<string> PhoneNumbers { get; set; } = new();
    public List<TeacherScientificAchievementDto> ScientificAchievements { get; set; } = new();
}

public class TeacherScientificAchievementDto
{
    public string Title { get; set; } = default!;
    public string? Description { get; set; }
    public DateOnly? AchievementDate { get; set; }
}

public class TeacherSupervisionDto
{
    public Guid Id { get; set; }
    public Guid SupervisorTeacherId { get; set; }
    public string SupervisorName { get; set; } = default!;
    public Guid TeacherId { get; set; }
    public string TeacherName { get; set; } = default!;
    public DateOnly SupervisionDate { get; set; }
    public decimal GradeOfManagement { get; set; }
    public decimal GradeOfDiscipline { get; set; }
    public decimal GradeOfScientificAbility { get; set; }
    public string? Notes { get; set; }
}
