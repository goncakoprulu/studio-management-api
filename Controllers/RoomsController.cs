using Microsoft.AspNetCore.Mvc;
using StudioManagement.DTOs;
using StudioManagement.Services;

namespace StudioManagement.Controllers;

[ApiController]
[Route("api/rooms")]
public class RoomsController(RoomService service) : ControllerBase
{
    [HttpGet]
    [HttpGet("getRooms", Order = 1)]
    public ActionResult<IReadOnlyList<LookupDto>> GetRooms()
    {
        return Ok(service.GetRooms());
    }
}
