using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SkillsController : ControllerBase
{
    private readonly IMediator _mediator;

    public SkillsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    //[HttpGet]
    //public IActionResult GetSkills()
    //{
    //    // This will be implemented with proper queries
    //    return Ok(new { message = "Skill Matrix API is running with MediatR!" });
    //}
}
