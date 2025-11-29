using InterAdria.API.Authentication;
using Microsoft.AspNetCore.Mvc;

namespace InterAdria.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly ITokenService _tokenService;

    public AuthController(ITokenService tokenService)
    {
        _tokenService = tokenService;
    }

    [HttpPost("login")]
    public IActionResult Login([FromBody] LoginRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Username) || string.IsNullOrWhiteSpace(request.Password))
        {
            return BadRequest(new { message = "Username and password are required" });
        }

        if (request.Username == "admin" && request.Password == "admin123")
        {
            var token = _tokenService.GenerateToken(request.Username);
            return Ok(new
            {
                Token = token,
                Username = request.Username,
                ExpiresIn = 3600
            });
        }

        return Unauthorized(new { message = "Invalid credentials" });
    }
}
