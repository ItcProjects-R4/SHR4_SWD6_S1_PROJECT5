using System;
using HalaqaEduManager.Domain.Enums;

namespace HalaqaEduManager.Application.DTOs;

public class PreparationDto
{
    public Guid Id { get; set; }
    public Guid StudentId { get; set; }
    public string StudentName { get; set; } = default!;
    public Guid? TeacherId { get; set; }
    public string? TeacherName { get; set; }
    public Guid SurahId { get; set; }
    public int SurahNumber { get; set; }
    public string SurahNameArabic { get; set; } = default!;
    public string SurahNameEnglish { get; set; } = default!;
    public Guid? HalaqaId { get; set; }
    public string? HalaqaName { get; set; }
    public DateTime PreparationDate { get; set; }
    public DateTime? DueDate { get; set; }
    public PreparationType Type { get; set; }
    public PreparationStatus Status { get; set; }
    public int StartingAyah { get; set; }
    public int EndingAyah { get; set; }
    public string? Notes { get; set; }
    public DateTime CreatedAt { get; set; }
}
