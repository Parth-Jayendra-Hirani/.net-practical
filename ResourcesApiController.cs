using CampusPilot.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CampusPilot.Controllers;

[ApiController]
[Route("api/resources")]
public class ResourcesApiController(CampusDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await db.Resources.AsNoTracking()
        .Where(r => r.IsActive).OrderBy(r => r.Name).ToListAsync());
}
