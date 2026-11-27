using CampusPilot.Models;
using CampusPilot.Services;
using Microsoft.AspNetCore.Mvc;

namespace CampusPilot.Controllers;

[ApiController]
[Route("api/bookings")]
public class BookingsApiController(BookingService service) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] string? search, [FromQuery] string? status) =>
        Ok(await service.ListAsync(search, status));

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var booking = await service.FindAsync(id);
        return booking is null ? NotFound(new { error = "Booking not found." }) : Ok(booking);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] BookingInput input)
    {
        var result = await service.CreateAsync(input);
        if (!result.Succeeded) return Conflict(new { error = result.Error });
        return CreatedAtAction(nameof(GetById), new { id = result.Booking!.Id }, result.Booking);
    }

    [HttpPatch("{id:int}/status")]
    public async Task<IActionResult> ChangeStatus(int id, [FromBody] BookingStatusInput input)
    {
        if (await service.FindAsync(id) is null)
            return NotFound(new { error = "Booking not found." });
        var result = await service.ChangeStatusAsync(id, input.Status);
        return result.Succeeded ? Ok(result.Booking) : Conflict(new { error = result.Error });
    }
}
