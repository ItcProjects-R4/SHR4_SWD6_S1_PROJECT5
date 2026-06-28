using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using HalaqaEduManager.Application.DTOs;
using HalaqaEduManager.Application.Features.Teachers.Commands;
using HalaqaEduManager.Application.Features.Teachers.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HalaqaEduManager.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Policy = "AdminOrTeacher")]
public class TeachersController : ControllerBase
{
    private readonly ISender _mediator;

    public TeachersController(ISender mediator)
    {
        _mediator = mediator;
    }

    [HttpPost]
    [Authorize(Policy = "AdminOnly")]
    public async Task<ActionResult<TeacherDto>> Create([FromBody] CreateTeacherCommand command)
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
    [Authorize(Policy = "AdminOnly")]
    public async Task<ActionResult<TeacherDto>> Update(Guid id, [FromBody] UpdateTeacherCommand command)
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
    [Authorize(Policy = "AdminOnly")]
    public async Task<ActionResult<bool>> Delete(Guid id)
    {
        try
        {
            var response = await _mediator.Send(new DeleteTeacherCommand(id));
            return Ok(response);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<TeacherDto>> GetById(Guid id)
    {
        try
        {
            var response = await _mediator.Send(new GetTeacherByIdQuery(id));
            return Ok(response);
        }
        catch (Exception ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    [HttpGet]
    public async Task<ActionResult<List<TeacherDto>>> GetAll()
    {
        try
        {
            var response = await _mediator.Send(new GetTeachersListQuery());
            return Ok(response);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPost("{id}/supervision")]
    public async Task<ActionResult<TeacherSupervisionDto>> CreateSupervision(Guid id, [FromBody] CreateTeacherSupervisionCommand command)
    {
        if (id != command.TeacherId)
        {
            return BadRequest(new { message = "Teacher ID mismatch." });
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

    [HttpGet("{id}/supervision")]
    public async Task<ActionResult<List<TeacherSupervisionDto>>> GetSupervisions(Guid id)
    {
        try
        {
            var response = await _mediator.Send(new GetTeacherSupervisionsQuery(id));
            return Ok(response);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}
