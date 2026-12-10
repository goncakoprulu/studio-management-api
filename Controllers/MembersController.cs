using Microsoft.AspNetCore.Mvc;
using StudioManagement.DTOs;
using StudioManagement.Services;

namespace StudioManagement.Controllers;

[ApiController]
[Route("api/members")]
public class MembersController(
    MemberService members,
    MemberLessonService lessons,
    MembershipFeeService fees) : ControllerBase
{
    [HttpGet]
    [HttpGet("getMembers", Order = 1)]
    public ActionResult<IReadOnlyList<MemberDto>> GetMembers()
    {
        return Ok(members.GetMembers());
    }

    [HttpGet("{id:int}")]
    // Alt yolun sırası yüksek olduğu için CreatedAtAction mevcut kısa Location yolunu korur.
    [HttpGet("getMemberById/{id:int}", Order = 1)]
    public ActionResult<MemberDto> GetById(int id)
    {
        return Ok(members.GetById(id));
    }

    [HttpPost]
    [HttpPost("createMember", Order = 1)]
    public ActionResult<MemberDto> Create(MemberRequest request)
    {
        var member = members.Create(request);
        return CreatedAtAction(nameof(GetById), new { id = member.Id }, member);
    }

    [HttpPut("{id:int}")]
    [HttpPut("updateMember/{id:int}", Order = 1)]
    public ActionResult<MemberDto> Update(int id, MemberRequest request)
    {
        return Ok(members.Update(id, request));
    }

    [HttpGet("{id:int}/lessons")]
    [HttpGet("getMemberLessons/{id:int}", Order = 1)]
    public ActionResult<MemberLessonsDto> GetLessons(int id)
    {
        return Ok(lessons.GetLessons(id));
    }

    [HttpPut("{id:int}/lessons")]
    [HttpPut("updateMemberLessons/{id:int}", Order = 1)]
    public ActionResult<MemberLessonsDto> UpdateLessons(int id, MemberLessonsRequest request)
    {
        return Ok(lessons.UpdateLessons(id, request));
    }

    [HttpGet("{id:int}/monthly-fee")]
    [HttpGet("getMemberMonthlyFee/{id:int}", Order = 1)]
    public ActionResult<MonthlyFeeDto> GetMonthlyFee(int id)
    {
        return Ok(fees.GetMonthlyFee(id));
    }

    [HttpPut("{id:int}/monthly-fee")]
    [HttpPut("updateMemberMonthlyFee/{id:int}", Order = 1)]
    public ActionResult<MonthlyFeeDto> UpdateMonthlyFee(int id, MonthlyFeeRequest request)
    {
        return Ok(fees.UpdateMonthlyFee(id, request));
    }

    [HttpGet("{id:int}/dues/{period}")]
    [HttpGet("getMemberDue/{id:int}/{period}", Order = 1)]
    public ActionResult<MembershipDueDto> GetDue(int id, string period)
    {
        return Ok(fees.GetDue(id, period));
    }

    [HttpPut("{id:int}/dues/{period}")]
    [HttpPut("updateMemberDue/{id:int}/{period}", Order = 1)]
    public ActionResult<MembershipDueDto> UpdateDue(int id, string period, MembershipDueRequest request)
    {
        return Ok(fees.UpdateDue(id, period, request));
    }
}
