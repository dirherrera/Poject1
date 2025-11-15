using Microsoft.AspNetCore.Mvc;
using WebApi.Services;
using WebApi.Data;

namespace WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CandidateController : ControllerBase
{
    private readonly ICandidate _candidateService;

    public CandidateController(ICandidate candidateService)
    {
        _candidateService = candidateService;
    }

    [HttpGet("resume")]
    public IActionResult GetResume()
    {
        _candidateService.GetResume();
        return Ok();
    }

    [HttpPost("addSkill")]
    public IActionResult AddSkill([FromQuery] int CandidateId, [FromBody] Skill skill)
    {
        _candidateService.AddSkill(skill);
        return Ok();
    }
}