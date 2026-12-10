using Microsoft.AspNetCore.Mvc;
using StudioManagement.DTOs;
using StudioManagement.Services;

namespace StudioManagement.Controllers;

[ApiController]
[Route("api/sessions")]
public class SessionsController(SessionService service) : ControllerBase
{
    [HttpGet("today")]
    [HttpGet("getTodaySessions", Order = 1)]
    public ActionResult<IReadOnlyList<TodaySessionDto>> GetToday()
    {
        return Ok(service.GetToday());
    }

    [HttpGet]
    [HttpGet("getSessions", Order = 1)]
    public ActionResult<IReadOnlyList<SessionDto>> GetSessions([FromQuery] DateOnly? date, [FromQuery] int? roomId)
        => Ok(service.GetSessions(date, roomId));

    [HttpGet("{id:int}")]
    // Alt yolun sırası yüksek olduğu için CreatedAtAction mevcut kısa Location yolunu korur.
    [HttpGet("getSessionById/{id:int}", Order = 1)]
    public ActionResult<SessionDto> GetById(int id)
    {
        return Ok(service.GetById(id));
    }

    [HttpPost]
    [HttpPost("createSession", Order = 1)]
    public ActionResult<SessionDto> Create(SessionRequest request)
    {
        var session = service.Create(request);
        return CreatedAtAction(nameof(GetById), new { id = session.Id }, session);
    }

    [HttpPut("{id:int}")]
    [HttpPut("updateSession/{id:int}", Order = 1)]
    public ActionResult<SessionDto> Update(int id, SessionRequest request)
    {
        return Ok(service.Update(id, request));
    }
}
