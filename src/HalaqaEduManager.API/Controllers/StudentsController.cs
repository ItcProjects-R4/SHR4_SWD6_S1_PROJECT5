using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using HalaqaEduManager.Application.DTOs;
using HalaqaEduManager.Application.Features.Students.Commands;
using HalaqaEduManager.Application.Features.Students.Queries;
using HalaqaEduManager.Application.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HalaqaEduManager.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StudentsController : ControllerBase
{
    private readonly ISender _mediator;
    private readonly ICurrentUserService _currentUserService;

    public StudentsController(ISender mediator, ICurrentUserService currentUserService)
    {
        _mediator = mediator;
        _currentUserService = currentUserService;
    }

    [HttpPost]
    [Authorize(Policy = "AdminOrTeacher")]
    public async Task<ActionResult<StudentDto>> Create([FromBody] CreateStudentCommand command)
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

    [HttpPut("{id}")]
    [Authorize(Policy = "AdminOrTeacher")]
    public async Task<ActionResult<StudentDto>> Update(Guid id, [FromBody] UpdateStudentCommand command)
    {
        if (id != command.Id)
        {
            return BadRequest(new { message = "ID mismatch." });
        }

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

    [HttpDelete("{id}")]
    [Authorize(Policy = "AdminOrTeacher")]
    public async Task<ActionResult<bool>> Delete(Guid id)
    {
        try
        {
            var response = await _mediator.Send(new DeleteStudentCommand(id));
            return Ok(response);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpGet("{id}")]
    [Authorize]
    public async Task<ActionResult<StudentDto>> GetById(Guid id)
    {
        try
        {
            // Authorization check: Admin, Teacher, or the student themselves can view
            if (!_currentUserService.HasAnyRole("Admin", "Teacher"))
            {
                // If not admin or teacher, check if this is the student's own data
                var student = await _mediator.Send(new GetStudentByIdQuery(id));
                if (student?.UserId != _currentUserService.UserId)
                {
                    return Forbid();
                }
            }

            var response = await _mediator.Send(new GetStudentByIdQuery(id));
            return Ok(response);
        }
        catch (Exception ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    [HttpGet]
    [Authorize(Policy = "AdminOrTeacher")]
    public async Task<ActionResult<List<StudentDto>>> GetAll()
    {
        try
        {
            Guid? teacherUserId = null;
            if (!_currentUserService.HasRole("Admin") && _currentUserService.HasRole("Teacher"))
            {
                teacherUserId = _currentUserService.UserId;
            }

            var response = await _mediator.Send(new GetStudentsListQuery(teacherUserId));
            return Ok(response);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpGet("guardian/children")]
    [Authorize(Policy = "AdminOrTeacherOrGuardian")]
    public async Task<ActionResult<List<StudentDto>>> GetGuardianChildren()
    {
        try
        {
            // Only guardians can access this endpoint (or admins/teachers for testing)
            if (!_currentUserService.HasAnyRole("Admin", "Teacher"))
            {
                // Get guardian's user ID and find their children
                var guardianUserId = _currentUserService.UserId;
                if (guardianUserId == null)
                {
                    return Unauthorized(new { message = "User not authenticated." });
                }

                // This would require a new query to get students by guardian
                // For now, we'll return all students (to be implemented properly)
                var response = await _mediator.Send(new GetStudentsListQuery());
                return Ok(response);
            }

            // Admins and teachers can see all students
            var allStudents = await _mediator.Send(new GetStudentsListQuery());
            return Ok(allStudents);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPost("{id}/halaqas")]
    [Authorize(Policy = "AdminOrTeacher")]
    public async Task<ActionResult<bool>> AssignHalaqa(Guid id, [FromBody] AssignStudentHalaqaRequest request)
    {
        try
        {
            var response = await _mediator.Send(new AssignStudentToHalaqaCommand(id, request.HalaqaId, request.JoinDate));
            return Ok(response);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpDelete("{id}/halaqas/{halaqaId}")]
    [Authorize(Policy = "AdminOrTeacher")]
    public async Task<ActionResult<bool>> RemoveHalaqa(Guid id, Guid halaqaId, [FromQuery] DateOnly leaveDate)
    {
        try
        {
            var response = await _mediator.Send(new RemoveStudentFromHalaqaCommand(id, halaqaId, leaveDate));
            return Ok(response);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}

public class AssignStudentHalaqaRequest
{
    public Guid HalaqaId { get; set; }
    public DateOnly JoinDate { get; set; }
}
