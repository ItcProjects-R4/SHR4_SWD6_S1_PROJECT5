using System;
using System.Collections.Generic;

namespace HalaqaEduManager.Application.DTOs;

public class StudentCommitteeDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = default!;
    public string? Description { get; set; }
    public bool IsActive { get; set; }
    public List<StudentCommitteeMembershipDto> Members { get; set; } = new();
    public List<StudentCommitteeManagerDto> Managers { get; set; } = new();
}

public class StudentCommitteeMembershipDto
{
    public Guid StudentId { get; set; }
    public string StudentName { get; set; } = default!;
    public DateOnly JoinDate { get; set; }
    public DateOnly? LeaveDate { get; set; }
    public bool IsCurrent { get; set; }
}

public class StudentCommitteeManagerDto
{
    public Guid StudentId { get; set; }
    public string StudentName { get; set; } = default!;
    public DateOnly StartDate { get; set; }
    public DateOnly? EndDate { get; set; }
    public bool IsCurrent { get; set; }
}
