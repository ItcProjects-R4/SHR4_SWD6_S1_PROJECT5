using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using HalaqaEduManager.Application.DTOs;
using HalaqaEduManager.Application.Features.Operations.Commands;
using HalaqaEduManager.Application.Features.Students.Queries;
using HalaqaEduManager.Application.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HalaqaEduManager.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class OperationsController : ControllerBase
{
    private readonly ISender _mediator;
    private readonly ICurrentUserService _currentUserService;

    public OperationsController(ISender mediator, ICurrentUserService currentUserService)
    {
        _mediator = mediator;
        _currentUserService = currentUserService;
    }

    [HttpPost("attendance")]
    [Authorize(Policy = "AdminOrTeacher")]
    public async Task<ActionResult<bool>> RecordAttendance([FromBody] RecordAttendanceCommand command)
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

    [HttpGet("attendance")]
    [Authorize(Policy = "AdminOrTeacher")]
    public async Task<ActionResult<List<AttendanceDto>>> GetAttendance([FromQuery] Guid halaqaId, [FromQuery] DateOnly date)
    {
        try
        {
            var response = await _mediator.Send(new GetHalaqaAttendanceQuery(halaqaId, date));
            return Ok(response);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPost("recitations")]
    [Authorize(Policy = "AdminOrTeacher")]
    public async Task<ActionResult<RecitationDto>> RecordRecitation([FromBody] RecordRecitationCommand command)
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

    [HttpGet("recitations/student/{studentId}")]
    public async Task<ActionResult<List<RecitationDto>>> GetRecitations(Guid studentId)
    {
        try
        {
            // Authorization check: Admin, Teacher, or the student themselves can view
            if (!_currentUserService.HasAnyRole("Admin", "Teacher"))
            {
                // If not admin or teacher, check if this is the student's own data
                var student = await _mediator.Send(new GetStudentByIdQuery(studentId));
                if (student?.UserId != _currentUserService.UserId)
                {
                    return Forbid();
                }
            }

            var response = await _mediator.Send(new GetStudentRecitationsQuery(studentId));
            return Ok(response);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPost("preparations")]
    [Authorize(Policy = "AdminOrTeacher")]
    public async Task<ActionResult<PreparationDto>> RecordPreparation([FromBody] RecordPreparationCommand command)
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

    [HttpGet("preparations/student/{studentId}")]
    public async Task<ActionResult<List<PreparationDto>>> GetPreparations(Guid studentId)
    {
        try
        {
            // Authorization check: Admin, Teacher, or the student themselves can view
            if (!_currentUserService.HasAnyRole("Admin", "Teacher"))
            {
                // If not admin or teacher, check if this is the student's own data
                var student = await _mediator.Send(new GetStudentByIdQuery(studentId));
                if (student?.UserId != _currentUserService.UserId)
                {
                    return Forbid();
                }
            }

            var response = await _mediator.Send(new GetStudentPreparationsQuery(studentId));
            return Ok(response);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}
