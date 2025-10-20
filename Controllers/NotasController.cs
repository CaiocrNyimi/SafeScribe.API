using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.IdentityModel.Tokens.Jwt;
using SafeScribe.API.DTOs;
using SafeScribe.API.Models;
using SafeScribe.API.Services;

namespace SafeScribe.API.Controllers;

[ApiController]
[Route("api/v1/notas")]
[Authorize]
public class NotasController : ControllerBase
{
    private static List<Note> _notes = new();
    private static int _nextNoteId = 1;

    [HttpPost]
    [Authorize(Roles = $"{UserRoles.Editor},{UserRoles.Admin}")]
    public IActionResult CriarNota(NoteCreateDto dto)
    {
        var userId = int.Parse(User.FindFirst("UserId")!.Value);

        var note = new Note
        {
            Id = _nextNoteId++,
            Title = dto.Title,
            Content = dto.Content,
            CreatedAt = DateTime.UtcNow,
            UserId = userId
        };

        _notes.Add(note);
        return CreatedAtAction(nameof(ObterNota), new { id = note.Id }, note);
    }

    [HttpGet("{id}")]
    public IActionResult ObterNota(int id)
    {
        var userId = int.Parse(User.FindFirst("UserId")!.Value);
        var role = User.FindFirst(System.Security.Claims.ClaimTypes.Role)!.Value;

        var note = _notes.FirstOrDefault(n => n.Id == id);
        if (note == null) return NotFound();

        if (note.UserId != userId && role != UserRoles.Admin)
            return Forbid();

        return Ok(note);
    }

    [HttpPut("{id}")]
    public IActionResult AtualizarNota(int id, NoteCreateDto dto)
    {
        var userId = int.Parse(User.FindFirst("UserId")!.Value);
        var role = User.FindFirst(System.Security.Claims.ClaimTypes.Role)!.Value;

        var note = _notes.FirstOrDefault(n => n.Id == id);
        if (note == null) return NotFound();

        if (note.UserId != userId && role != UserRoles.Admin)
            return Forbid();

        note.Title = dto.Title;
        note.Content = dto.Content;
        return Accepted(note);
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = UserRoles.Admin)]
    public IActionResult ApagarNota(int id)
    {
        var note = _notes.FirstOrDefault(n => n.Id == id);
        if (note == null) return NotFound();

        _notes.Remove(note);
        return NoContent();
    }
}