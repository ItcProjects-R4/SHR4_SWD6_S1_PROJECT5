using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using HalaqaEduManager.Application.DTOs;
using HalaqaEduManager.Application.Features.Guardians.Commands;
using HalaqaEduManager.Application.Features.Guardians.Queries;
using HalaqaEduManager.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HalaqaEduManager.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Policy = "AdminOrTeacher")]
public class GuardiansController : ControllerBase
{
    private readonly ISender _mediator;

    public GuardiansController(ISender mediator)
    {
        _mediator = mediator;
    }

    [HttpPost]
    public async Task<ActionResult<GuardianDto>> Create([FromBody] CreateGuardianCommand command)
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
    public async Task<ActionResult<GuardianDto>> Update(Guid id, [FromBody] UpdateGuardianCommand command)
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
            var response = await _mediator.Send(new DeleteGuardianCommand(id));
            return Ok(response);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<GuardianDto>> GetById(Guid id)
    {
        try
        {
            var response = await _mediator.Send(new GetGuardianByIdQuery(id));
            return Ok(response);
        }
        catch (Exception ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    [HttpGet]
    public async Task<ActionResult<List<GuardianDto>>> GetAll()
    {
        try
        {
            var response = await _mediator.Send(new GetGuardiansListQuery());
            return Ok(response);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPost("{id}/students")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<ActionResult<bool>> AssignStudent(Guid id, [FromBody] AssignStudentToGuardianRequest request)
    {
        try
        {
            var response = await _mediator.Send(new AssignStudentToGuardianCommand(
                request.StudentId, id, request.RelationshipType, request.IsPrimary));
            return Ok(response);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}

public class AssignStudentToGuardianRequest
{
    public Guid StudentId { get; set; }
    public RelationshipType RelationshipType { get; set; }
    public bool IsPrimary { get; set; }
}
