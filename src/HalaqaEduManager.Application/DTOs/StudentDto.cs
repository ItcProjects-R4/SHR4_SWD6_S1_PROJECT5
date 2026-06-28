using System;
using System.Collections.Generic;
using HalaqaEduManager.Domain.Enums;

namespace HalaqaEduManager.Application.DTOs;

public class StudentDto
{
    public Guid Id { get; set; }
    public Guid? UserId { get; set; }
    public string FirstName { get; set; } = default!;
    public string LastName { get; set; } = default!;
    public DateOnly DateOfBirth { get; set; }
    public Gender Gender { get; set; }
    public int Level { get; set; }
    public DateOnly EnrollmentDate { get; set; }
    public bool IsActive { get; set; }
    public string? Email { get; set; }
    public List<StudentGuardianDto> Guardians { get; set; } = new();
    public List<StudentHalaqaDto> Halaqas { get; set; } = new();
}

public class StudentGuardianDto
{
    public Guid GuardianId { get; set; }
    public string GuardianName { get; set; } = default!;
    public RelationshipType RelationshipType { get; set; }
    public bool IsPrimary { get; set; }
    public string? Email { get; set; }
    public List<string> PhoneNumbers { get; set; } = new();
}

public class StudentHalaqaDto
{
    public Guid HalaqaId { get; set; }
    public string HalaqaName { get; set; } = default!;
    public DateOnly JoinDate { get; set; }
    public DateOnly? LeaveDate { get; set; }
    public bool IsCurrent { get; set; }
}
