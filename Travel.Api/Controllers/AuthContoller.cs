using Microsoft.AspNetCore.Mvc;
using Travel.Api.Services;
using Travel.Api.DTOs;
//using Microsoft.AspNetCore.Identity.Data;
namespace Travel.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("register")]
    public IActionResult Register([FromBody] RegisterRequest request)
    {
        try
        {
            string token = _authService.Register(request.Username, request.Email, request.Password);
        
            return Ok(new { token });
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPost("login")]
    public IActionResult Login([FromBody] LoginRequest request)
    {
        try
        {
            string token = _authService.Login(
                request.Email,
                request.Password
            );
            return Ok(new { token });
        }
        catch (Exception ex)
        {
            return Unauthorized(new { message = ex.Message });
        }
    }
}
