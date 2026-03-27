using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebAPI.Data;

namespace WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PoiController : ControllerBase
{
    private readonly AppDbContext _db;

    public PoiController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var pois = await _db.Pois
            .Include(p => p.Translations)
            .Where(p => p.IsActive)
            .Select(p => new
            {
                p.Id,
                p.Name,
                p.Description,
                p.Latitude,
                p.Longitude,
                p.RadiusMeters,
                Translations = p.Translations.Select(t => new
                {
                    t.Language,
                    t.Text
                })
            })
            .ToListAsync();

        return Ok(pois);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var poi = await _db.Pois
            .Include(p => p.Translations)
            .Where(p => p.Id == id)
            .Select(p => new
            {
                p.Id,
                p.Name,
                p.Description,
                p.Latitude,
                p.Longitude,
                p.RadiusMeters,
                Translations = p.Translations.Select(t => new
                {
                    t.Language,
                    t.Text
                })
            })
            .FirstOrDefaultAsync();

        if (poi == null)
            return NotFound();

        return Ok(poi);
    }
}