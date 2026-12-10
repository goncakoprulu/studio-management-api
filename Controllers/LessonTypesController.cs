using Microsoft.AspNetCore.Mvc;
using StudioManagement.DTOs;
using StudioManagement.Services;

namespace StudioManagement.Controllers;

[ApiController]
[Route("api/lesson-types")]
public class LessonTypesController(LessonTypeService service) : ControllerBase
{
    [HttpGet]
    [HttpGet("getLessonTypes", Order = 1)]
    public ActionResult<IReadOnlyList<LookupDto>> GetLessonTypes()
    {
        return Ok(service.GetLessonTypes());
    }
}
