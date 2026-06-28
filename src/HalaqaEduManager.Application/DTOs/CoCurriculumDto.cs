using System;
using System.Collections.Generic;
using HalaqaEduManager.Domain.Enums;

namespace HalaqaEduManager.Application.DTOs;

public class CoCurriculumDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = default!;
    public string? Description { get; set; }
    public bool IsActive { get; set; }
    public List<CoCurriculumTeacherDto> Teachers { get; set; } = new();
    public List<CoCurriculumStudentDto> Students { get; set; } = new();
}

public class CoCurriculumTeacherDto
{
    public Guid TeacherId { get; set; }
    public string TeacherName { get; set; } = default!;
    public DateOnly? StartDate { get; set; }
    public DateOnly? EndDate { get; set; }
    public bool IsActive { get; set; }
}

public class CoCurriculumStudentDto
{
    public Guid StudentId { get; set; }
    public string StudentName { get; set; } = default!;
    public DateOnly StartDate { get; set; }
    public DateOnly? EndDate { get; set; }
    public CoCurriculumStatus Status { get; set; }
    public decimal? Grade { get; set; }
}
