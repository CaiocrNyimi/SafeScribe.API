using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.IdentityModel.Tokens.Jwt;
using SafeScribe.API.DTOs;
using SafeScribe.API.Models;
using SafeScribe.API.Services;

namespace SafeScribe.API.Controllers;

[ApiController]
[Route("api/v1/auth")]
public class AuthController : ControllerBase
{
    private static List<User> _users = new();
    private static int _nextUserId = 1;

    private readonly ITokenService _tokenService;
    private readonly ITokenBlacklistService _blacklistService;

    public AuthController(ITokenService tokenService, ITokenBlacklistService blacklistService)
    {
        _tokenService = tokenService;
        _blacklistService = blacklistService;
    }

    [HttpPost("registrar")]
    public IActionResult Registrar(UserRegisterDto dto)
    {
        if (_users.Any(u => u.Username == dto.Username))
            return Conflict("Usuário já existe.");

        var user = new User
        {
            Id = _nextUserId++,
            Username = dto.Username,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
            Role = dto.Role
        };

        _users.Add(user);
        return Created("", new { message = "Usuário registrado com sucesso.", user.Id });
    }

    [HttpPost("login")]
    public IActionResult Login(LoginRequestDto dto)
    {
        var user = _users.FirstOrDefault(u => u.Username == dto.Username);
        if (user == null || !BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
            return Unauthorized("Credenciais inválidas.");

        var token = _tokenService.GenerateToken(user);
        return Ok(new { token });
    }

    [HttpPost("logout")]
    [Authorize]
    public async Task<IActionResult> Logout()
    {
        var jti = User.FindFirst(JwtRegisteredClaimNames.Jti)?.Value;
        if (jti != null)
        {
            await _blacklistService.AddToBlacklistAsync(jti);
            return Accepted(new { message = "Logout realizado com sucesso." });
        }

        return BadRequest("Token inválido.");
    }
}