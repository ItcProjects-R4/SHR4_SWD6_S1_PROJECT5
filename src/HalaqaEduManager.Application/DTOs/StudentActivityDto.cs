using System;
using System.Collections.Generic;
using HalaqaEduManager.Domain.Enums;

namespace HalaqaEduManager.Application.DTOs;

public class StudentActivityDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = default!;
    public string Description { get; set; } = default!;
    public DateTime ActivityDate { get; set; }
    public string? Location { get; set; }
    public List<StudentActivityParticipationDto> Participations { get; set; } = new();
    public List<StudentActivityOrganizationDto> Organizations { get; set; } = new();
}

public class StudentActivityParticipationDto
{
    public Guid StudentId { get; set; }
    public string StudentName { get; set; } = default!;
    public ActivityParticipationStatus ParticipationStatus { get; set; }
    public string? Notes { get; set; }
}

public class StudentActivityOrganizationDto
{
    public Guid StudentCommitteeId { get; set; }
    public string StudentCommitteeName { get; set; } = default!;
    public string? Role { get; set; }
    public string? Notes { get; set; }
}
