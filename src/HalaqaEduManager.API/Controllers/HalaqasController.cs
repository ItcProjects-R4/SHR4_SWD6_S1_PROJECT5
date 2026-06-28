using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using HalaqaEduManager.Application.DTOs;
using HalaqaEduManager.Application.Features.Halaqas.Commands;
using HalaqaEduManager.Application.Features.Halaqas.Queries;
using HalaqaEduManager.Domain.Enums;
using HalaqaEduManager.Application.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HalaqaEduManager.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Policy = "AdminOrTeacher")]
public class HalaqasController : ControllerBase
{
    private readonly ISender _mediator;
    private readonly ICurrentUserService _currentUserService;

    public HalaqasController(ISender mediator, ICurrentUserService currentUserService)
    {
        _mediator = mediator;
        _currentUserService = currentUserService;
    }

    [HttpPost]
    [Authorize(Policy = "AdminOnly")]
    public async Task<ActionResult<HalaqaDto>> Create([FromBody] CreateHalaqaCommand command)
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
    public async Task<ActionResult<HalaqaDto>> Update(Guid id, [FromBody] UpdateHalaqaCommand command)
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
            var response = await _mediator.Send(new DeleteHalaqaCommand(id));
            return Ok(response);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<HalaqaDto>> GetById(Guid id)
    {
        try
        {
            var response = await _mediator.Send(new GetHalaqaByIdQuery(id));
            return Ok(response);
        }
        catch (Exception ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    [HttpGet]
    public async Task<ActionResult<List<HalaqaDto>>> GetAll()
    {
        try
        {
            Guid? teacherUserId = null;
            if (!_currentUserService.HasRole("Admin") && _currentUserService.HasRole("Teacher"))
            {
                teacherUserId = _currentUserService.UserId;
            }

            var response = await _mediator.Send(new GetHalaqasListQuery(teacherUserId));
            return Ok(response);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPost("{id}/teachers")]
    public async Task<ActionResult<bool>> AssignTeacher(Guid id, [FromBody] AssignTeacherRequest request)
    {
        try
        {
            var response = await _mediator.Send(new AssignTeacherToHalaqaCommand(
                id, request.TeacherId, request.Role, request.StartDate));
            return Ok(response);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpDelete("{id}/teachers/{teacherId}")]
    public async Task<ActionResult<bool>> RemoveTeacher(Guid id, Guid teacherId, [FromQuery] DateOnly leaveDate)
    {
        try
        {
            var response = await _mediator.Send(new RemoveTeacherFromHalaqaCommand(id, teacherId, leaveDate));
            return Ok(response);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}

public class AssignTeacherRequest
{
    public Guid TeacherId { get; set; }
    public HalaqaTeacherRole Role { get; set; }
    public DateOnly StartDate { get; set; }
}
