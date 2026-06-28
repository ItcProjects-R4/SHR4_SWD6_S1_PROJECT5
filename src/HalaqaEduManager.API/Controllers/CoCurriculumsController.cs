using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using HalaqaEduManager.Application.DTOs;
using HalaqaEduManager.Application.Features.CoCurriculums.Commands;
using HalaqaEduManager.Application.Features.CoCurriculums.Queries;
using HalaqaEduManager.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HalaqaEduManager.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Policy = "AdminOrTeacher")]
public class CoCurriculumsController : ControllerBase
{
    private readonly ISender _mediator;

    public CoCurriculumsController(ISender mediator)
    {
        _mediator = mediator;
    }

    [HttpPost]
    public async Task<ActionResult<CoCurriculumDto>> Create([FromBody] CreateCoCurriculumCommand command)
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
    public async Task<ActionResult<CoCurriculumDto>> Update(Guid id, [FromBody] UpdateCoCurriculumCommand command)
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
            var response = await _mediator.Send(new DeleteCoCurriculumCommand(id));
            return Ok(response);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<CoCurriculumDto>> GetById(Guid id)
    {
        try
        {
            var response = await _mediator.Send(new GetCoCurriculumByIdQuery(id));
            return Ok(response);
        }
        catch (Exception ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    [HttpGet]
    public async Task<ActionResult<List<CoCurriculumDto>>> GetAll()
    {
        try
        {
            var response = await _mediator.Send(new GetCoCurriculumsListQuery());
            return Ok(response);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPost("{id}/teachers")]
    public async Task<ActionResult<bool>> AssignTeacher(Guid id, [FromBody] AssignCoCurriculumTeacherRequest request)
    {
        try
        {
            var response = await _mediator.Send(new AssignTeacherToCoCurriculumCommand(id, request.TeacherId, request.StartDate));
            return Ok(response);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpDelete("{id}/teachers/{teacherId}")]
    public async Task<ActionResult<bool>> RemoveTeacher(Guid id, Guid teacherId, [FromQuery] DateOnly endDate)
    {
        try
        {
            var response = await _mediator.Send(new RemoveTeacherFromCoCurriculumCommand(id, teacherId, endDate));
            return Ok(response);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPost("{id}/students")]
    public async Task<ActionResult<bool>> EnrollStudent(Guid id, [FromBody] EnrollCoCurriculumStudentRequest request)
    {
        try
        {
            var response = await _mediator.Send(new EnrollStudentInCoCurriculumCommand(id, request.StudentId, request.StartDate));
            return Ok(response);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPut("{id}/students/{studentId}/grade")]
    public async Task<ActionResult<bool>> UpdateStudentGrade(Guid id, Guid studentId, [FromBody] UpdateStudentCoCurriculumGradeRequest request)
    {
        try
        {
            var response = await _mediator.Send(new UpdateStudentCoCurriculumGradeCommand(
                id, studentId, request.Status, request.Grade, request.EndDate));
            return Ok(response);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}

public class AssignCoCurriculumTeacherRequest
{
    public Guid TeacherId { get; set; }
    public DateOnly StartDate { get; set; }
}

public class EnrollCoCurriculumStudentRequest
{
    public Guid StudentId { get; set; }
    public DateOnly StartDate { get; set; }
}

public class UpdateStudentCoCurriculumGradeRequest
{
    public CoCurriculumStatus Status { get; set; }
    public decimal? Grade { get; set; }
    public DateOnly? EndDate { get; set; }
}
