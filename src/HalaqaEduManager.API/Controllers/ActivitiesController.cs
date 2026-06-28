using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using HalaqaEduManager.Application.DTOs;
using HalaqaEduManager.Application.Features.Activities.Commands;
using HalaqaEduManager.Application.Features.Activities.Queries;
using HalaqaEduManager.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HalaqaEduManager.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Policy = "AdminOrTeacher")]
public class ActivitiesController : ControllerBase
{
    private readonly ISender _mediator;

    public ActivitiesController(ISender mediator)
    {
        _mediator = mediator;
    }

    [HttpPost]
    public async Task<ActionResult<StudentActivityDto>> Create([FromBody] CreateStudentActivityCommand command)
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
    public async Task<ActionResult<StudentActivityDto>> Update(Guid id, [FromBody] UpdateStudentActivityCommand command)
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
    public async Task<ActionResult<bool>> Delete(Guid id)
    {
        try
        {
            var response = await _mediator.Send(new DeleteStudentActivityCommand(id));
            return Ok(response);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<StudentActivityDto>> GetById(Guid id)
    {
        try
        {
            var response = await _mediator.Send(new GetStudentActivityByIdQuery(id));
            return Ok(response);
        }
        catch (Exception ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    [HttpGet]
    public async Task<ActionResult<List<StudentActivityDto>>> GetAll()
    {
        try
        {
            var response = await _mediator.Send(new GetStudentActivitiesListQuery());
            return Ok(response);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPost("{id}/participations")]
    public async Task<ActionResult<bool>> RecordParticipation(Guid id, [FromBody] RecordActivityParticipationRequest request)
    {
        try
        {
            var response = await _mediator.Send(new RecordActivityParticipationCommand(
                id, request.StudentId, request.ParticipationStatus, request.Notes));
            return Ok(response);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPost("{id}/organizations")]
    public async Task<ActionResult<bool>> AssignCommittee(Guid id, [FromBody] AssignActivityCommitteeRequest request)
    {
        try
        {
            var response = await _mediator.Send(new AssignCommitteeToActivityCommand(
                id, request.StudentCommitteeId, request.Role, request.Notes));
            return Ok(response);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}

public class RecordActivityParticipationRequest
{
    public Guid StudentId { get; set; }
    public ActivityParticipationStatus ParticipationStatus { get; set; }
    public string? Notes { get; set; }
}

public class AssignActivityCommitteeRequest
{
    public Guid StudentCommitteeId { get; set; }
    public string? Role { get; set; }
    public string? Notes { get; set; }
}
