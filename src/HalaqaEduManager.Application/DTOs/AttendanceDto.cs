using System;
using HalaqaEduManager.Domain.Enums;

namespace HalaqaEduManager.Application.DTOs;

public class AttendanceDto
{
    public Guid Id { get; set; }
    public Guid StudentId { get; set; }
    public string StudentName { get; set; } = default!;
    public Guid HalaqaId { get; set; }
    public string HalaqaName { get; set; } = default!;
    public DateOnly AttendanceDate { get; set; }
    public AttendanceStatus Status { get; set; }
    public Guid? RecordedByTeacherId { get; set; }
    public string? RecordedByTeacherName { get; set; }
    public string? Notes { get; set; }
    public DateTime CreatedAt { get; set; }
}
