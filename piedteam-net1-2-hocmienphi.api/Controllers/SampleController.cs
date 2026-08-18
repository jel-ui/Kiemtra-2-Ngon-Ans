using Microsoft.AspNetCore.Mvc;
using piedteam_net1_2_hocmienphi.repository;

namespace piedteam_net1_2_hocmienphi.api.Controllers;

[ApiController]
[Route("[controller]")]
public class SampleController : ControllerBase
{
    public SampleController()
    {
    }

    [HttpGet("")]
    public IActionResult SampleGet()
    {
        return Ok();
    }
}