using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using HalaqaEduManager.Application.DTOs;
using HalaqaEduManager.Application.Features.Achievements.Commands;
using HalaqaEduManager.Application.Features.Achievements.Queries;
using HalaqaEduManager.Application.Features.Teachers.Queries;
using HalaqaEduManager.Application.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HalaqaEduManager.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class AchievementsController : ControllerBase
{
    private readonly ISender _mediator;
    private readonly ICurrentUserService _currentUserService;

    public AchievementsController(ISender mediator, ICurrentUserService currentUserService)
    {
        _mediator = mediator;
        _currentUserService = currentUserService;
    }

    /// <summary>
    /// Create a new student achievement.
    /// </summary>
    [HttpPost]
    [Authorize(Policy = "AdminOrTeacher")]
    public async Task<ActionResult<StudentAchievementDto>> Create([FromBody] CreateAchievementCommand command)
    {
        try
        {
            var response = await _mediator.Send(command);
            return Ok(response);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Update an existing achievement.
    /// </summary>
    [HttpPut("{id}")]
    [Authorize(Policy = "AdminOrTeacher")]
    public async Task<ActionResult<StudentAchievementDto>> Update(Guid id, [FromBody] UpdateAchievementCommand command)
    {
        if (id != command.Id)
            return BadRequest(new { message = "ID mismatch." });

        try
        {
            var response = await _mediator.Send(command);
            return Ok(response);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Delete an achievement.
    /// </summary>
    [HttpDelete("{id}")]
    [Authorize(Policy = "AdminOrTeacher")]
    public async Task<ActionResult<bool>> Delete(Guid id)
    {
        try
        {
            var response = await _mediator.Send(new DeleteAchievementCommand(id));
            return Ok(response);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Get an achievement by ID.
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<StudentAchievementDto>> GetById(Guid id)
    {
        try
        {
            var response = await _mediator.Send(new GetAchievementByIdQuery(id));
            return Ok(response);
        }
        catch (Exception ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Get achievements: Admin gets all, Teacher gets only for their students.
    /// </summary>
    [HttpGet]
    [AllowAnonymous]
    public async Task<ActionResult<List<StudentAchievementDto>>> GetAll()
    {
        try
        {
            // Admin: return all achievements
            if (_currentUserService.HasRole("Admin"))
            {
                var all = await _mediator.Send(new GetAchievementsListQuery());
                return Ok(all);
            }

            // Teacher: return only achievements for students in their halaqas
            if (_currentUserService.HasRole("Teacher"))
            {
                var teachers = await _mediator.Send(new GetTeachersListQuery());
                var teacher = teachers.FirstOrDefault(t => t.UserId == _currentUserService.UserId);
                if (teacher == null)
                    return Ok(new List<StudentAchievementDto>());

                var response = await _mediator.Send(new GetAchievementsByTeacherQuery(teacher.Id));
                return Ok(response);
            }

            // Student: return only their own achievements
            if (_currentUserService.HasRole("Student"))
            {
                if (!_currentUserService.UserId.HasValue)
                    return Ok(new List<StudentAchievementDto>());

                var response = await _mediator.Send(new GetAchievementsByStudentQuery(_currentUserService.UserId.Value));
                return Ok(response);
            }

            // Other roles / unauthenticated: return public achievements
            var publicAll = await _mediator.Send(new GetAchievementsListQuery());
            return Ok(publicAll);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Get achievements for a specific student.
    /// </summary>
    [HttpGet("student/{studentId}")]
    public async Task<ActionResult<List<StudentAchievementDto>>> GetByStudent(Guid studentId)
    {
        try
        {
            // Admin can view any student's achievements
            if (_currentUserService.HasRole("Admin"))
            {
                var resp = await _mediator.Send(new GetAchievementsByStudentQuery(studentId));
                return Ok(resp);
            }

            // Teacher can view only students in their halaqas
            if (_currentUserService.HasRole("Teacher"))
            {
                var teachers = await _mediator.Send(new GetTeachersListQuery());
                var teacher = teachers.FirstOrDefault(t => t.UserId == _currentUserService.UserId);
                if (teacher == null)
                    return Forbid();

                var teacherAchievements = await _mediator.Send(new GetAchievementsByTeacherQuery(teacher.Id));
                if (!teacherAchievements.Any(a => a.StudentId == studentId))
                    return Forbid();

                var resp = await _mediator.Send(new GetAchievementsByStudentQuery(studentId));
                return Ok(resp);
            }

            // Student can view only their own achievements
            if (_currentUserService.HasRole("Student"))
            {
                if (!_currentUserService.UserId.HasValue || _currentUserService.UserId.Value != studentId)
                    return Forbid();

                var resp = await _mediator.Send(new GetAchievementsByStudentQuery(studentId));
                return Ok(resp);
            }

            return Forbid();
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}
