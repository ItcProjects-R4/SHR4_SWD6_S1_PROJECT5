using System.Collections.Generic;
using System.Threading.Tasks;
using HalaqaEduManager.Domain.Entities;
using HalaqaEduManager.Persistence.Context;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HalaqaEduManager.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class SurahsController : ControllerBase
{
    private readonly AppDbContext _context;

    public SurahsController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<List<Surah>>> GetAll()
    {
        var surahs = await _context.Surahs.OrderBy(s => s.Number).ToListAsync();
        return Ok(surahs);
    }
}
