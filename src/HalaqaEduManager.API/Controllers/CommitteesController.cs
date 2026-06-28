using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using HalaqaEduManager.Application.DTOs;
using HalaqaEduManager.Application.Features.Committees.Commands;
using HalaqaEduManager.Application.Features.Committees.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HalaqaEduManager.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Policy = "AdminOrTeacher")]
public class CommitteesController : ControllerBase
{
    private readonly ISender _mediator;

    public CommitteesController(ISender mediator)
    {
        _mediator = mediator;
    }

    [HttpPost]
    public async Task<ActionResult<StudentCommitteeDto>> Create([FromBody] CreateStudentCommitteeCommand command)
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
    public async Task<ActionResult<StudentCommitteeDto>> Update(Guid id, [FromBody] UpdateStudentCommitteeCommand command)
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
            var response = await _mediator.Send(new DeleteStudentCommitteeCommand(id));
            return Ok(response);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<StudentCommitteeDto>> GetById(Guid id)
    {
        try
        {
            var response = await _mediator.Send(new GetStudentCommitteeByIdQuery(id));
            return Ok(response);
        }
        catch (Exception ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    [HttpGet]
    public async Task<ActionResult<List<StudentCommitteeDto>>> GetAll()
    {
        try
        {
            var response = await _mediator.Send(new GetStudentCommitteesListQuery());
            return Ok(response);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPost("{id}/members")]
    public async Task<ActionResult<bool>> AssignMember(Guid id, [FromBody] AssignCommitteeMemberRequest request)
    {
        try
        {
            var response = await _mediator.Send(new AssignStudentToCommitteeCommand(id, request.StudentId, request.JoinDate));
            return Ok(response);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpDelete("{id}/members/{studentId}")]
    public async Task<ActionResult<bool>> RemoveMember(Guid id, Guid studentId, [FromQuery] DateOnly leaveDate)
    {
        try
        {
            var response = await _mediator.Send(new RemoveStudentFromCommitteeCommand(id, studentId, leaveDate));
            return Ok(response);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPost("{id}/managers")]
    public async Task<ActionResult<bool>> AssignManager(Guid id, [FromBody] AssignCommitteeManagerRequest request)
    {
        try
        {
            var response = await _mediator.Send(new AssignCommitteeManagerCommand(id, request.StudentId, request.StartDate));
            return Ok(response);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpDelete("{id}/managers/{studentId}")]
    public async Task<ActionResult<bool>> RemoveManager(Guid id, Guid studentId, [FromQuery] DateOnly endDate)
    {
        try
        {
            var response = await _mediator.Send(new RemoveCommitteeManagerCommand(id, studentId, endDate));
            return Ok(response);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}

public class AssignCommitteeMemberRequest
{
    public Guid StudentId { get; set; }
    public DateOnly JoinDate { get; set; }
}

public class AssignCommitteeManagerRequest
{
    public Guid StudentId { get; set; }
    public DateOnly StartDate { get; set; }
}
