using Microsoft.AspNetCore.Mvc;
using piedteam_net1_2_hocmienphi.service.Models;
using AuthService = piedteam_net1_2_hocmienphi.service.AuthService;

namespace piedteam_net1_2_hocmienphi.api.Controllers;

[ApiController]
[Route("api/v1/auth")]
public class AuthController : ControllerBase
{
    private readonly AuthService.IService _authService;
    
    public AuthController(AuthService.IService authService)
    {
        _authService = authService;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register(AuthService.Request.RegisterRequest request)
    {
        var result = await _authService.Register(request);
        return Created("", ResponseBuilder.SuccessResponse(result
            , "Registered successfully"
            ,HttpContext.TraceIdentifier));
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(AuthService.Request.LoginRequest request)
    {
        var result = await _authService.Login(request);

        return Ok(ResponseBuilder.SuccessResponse(result,
            "Login successful",
            HttpContext.TraceIdentifier));
    }
}
