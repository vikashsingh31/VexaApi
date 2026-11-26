using Microsoft.AspNetCore.Mvc;

namespace VexaApi.Api.Controllers;

[ApiController]
[Route("/")]
public sealed class HomeController : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public IActionResult Get()
    {
        return Ok(new { message = "VexaApi is running." });
    }
}
