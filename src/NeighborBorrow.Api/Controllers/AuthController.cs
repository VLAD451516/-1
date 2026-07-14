using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using MediatR;
using NeighborBorrow.Application.Dtos;
using NeighborBorrow.Application.Features.Users.Commands;
using NeighborBorrow.Application.Features.Users.Queries;

namespace NeighborBorrow.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController(IMediator mediator, IConfiguration config) : ControllerBase
{
    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterRequest request)
    {
        var command = new RegisterUserCommand(request.Email, request.Password, request.FullName);
        var userId = await mediator.Send(command);
        return Ok(new { id = userId, message = "Регистрация успешна" });
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequest request)
    {
        var userId = await mediator.Send(new LoginUserQuery(request.Email, request.Password));
        
        if (userId == null)
            return Unauthorized("Неверный email или пароль");

        var token = GenerateJwtToken(userId.Value.ToString(), request.Email);
        return Ok(new { token });
    }

    [Authorize]
    [HttpGet("me")]
    public IActionResult GetMe()
    {
        return Ok(new { 
            Id = User.FindFirst(ClaimTypes.NameIdentifier)?.Value,
            Email = User.FindFirst(ClaimTypes.Email)?.Value 
        });
    }

    private string GenerateJwtToken(string userId, string email)
    {
        Claim[] claims = [
            new Claim(ClaimTypes.NameIdentifier, userId),
            new Claim(ClaimTypes.Email, email)
        ];

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(config["Jwt:Key"]!));
        var token = new JwtSecurityToken(
            issuer: config["Jwt:Issuer"],
            audience: config["Jwt:Audience"],
            claims: claims,
            expires: DateTime.Now.AddDays(7),
            signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256)
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}