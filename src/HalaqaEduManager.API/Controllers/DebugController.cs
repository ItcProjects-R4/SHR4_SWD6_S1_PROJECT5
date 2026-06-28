using System.Collections.Generic;
using System.Threading.Tasks;
using HalaqaEduManager.Application.DTOs;
using HalaqaEduManager.Application.Features.Achievements.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HalaqaEduManager.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DebugController : ControllerBase
{
    private readonly ISender _mediator;

    public DebugController(ISender mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("achievements/all")]
    [AllowAnonymous]
    public async Task<ActionResult<List<StudentAchievementDto>>> GetAllAchievements()
    {
        var all = await _mediator.Send(new GetAchievementsListQuery());
        return Ok(all);
    }

    [HttpGet("achievements/student/{studentId}")]
    [AllowAnonymous]
    public async Task<ActionResult<List<StudentAchievementDto>>> GetAchievementsByStudent(string studentId)
    {
        var resp = await _mediator.Send(new GetAchievementsByStudentQuery(System.Guid.Parse(studentId)));
        return Ok(resp);
    }
}
