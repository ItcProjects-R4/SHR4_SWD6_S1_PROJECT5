using System;
using System.Collections.Generic;
using HalaqaEduManager.Domain.Enums;

namespace HalaqaEduManager.Application.DTOs;

public class GuardianDto
{
    public Guid Id { get; set; }
    public Guid? UserId { get; set; }
    public string FirstName { get; set; } = default!;
    public string LastName { get; set; } = default!;
    public DateOnly DateOfBirth { get; set; }
    public bool IsActive { get; set; }
    public List<string> PhoneNumbers { get; set; } = new();
    public List<GuardianStudentDto> Students { get; set; } = new();
}

public class GuardianStudentDto
{
    public Guid StudentId { get; set; }
    public string StudentName { get; set; } = default!;
    public RelationshipType RelationshipType { get; set; }
    public bool IsPrimary { get; set; }
}
