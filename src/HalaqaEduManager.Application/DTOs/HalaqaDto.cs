using System;
using System.Collections.Generic;
using HalaqaEduManager.Domain.Enums;

namespace HalaqaEduManager.Application.DTOs;

public class HalaqaDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = default!;
    public string? Description { get; set; }
    public GenderType GenderType { get; set; }
    public int? Capacity { get; set; }
    public bool IsActive { get; set; }
    public List<HalaqaTeacherDto> Teachers { get; set; } = new();
    public List<HalaqaStudentDto> Students { get; set; } = new();
}

public class HalaqaTeacherDto
{
    public Guid TeacherId { get; set; }
    public string TeacherName { get; set; } = default!;
    public HalaqaTeacherRole Role { get; set; }
    public DateOnly StartDate { get; set; }
    public DateOnly? EndDate { get; set; }
    public bool IsActive { get; set; }
}

public class HalaqaStudentDto
{
    public Guid StudentId { get; set; }
    public string StudentName { get; set; } = default!;
    public DateOnly JoinDate { get; set; }
    public DateOnly? LeaveDate { get; set; }
    public bool IsCurrent { get; set; }
}
