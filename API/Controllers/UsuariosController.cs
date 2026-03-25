using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ZHPromptVideo.Api.DAL;
using ZHPromptVideo.Api.Models.DTOs.Get;

namespace ZHPromptVideo.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/usuarios")]
public sealed class UsuariosController(IUsuariosDal usuariosDal) : ControllerBase
{
    [HttpGet("me")]
    [ProducesResponseType<UsuarioResponse>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Me(CancellationToken cancellationToken)
    {
        var sub = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub");
        if (!long.TryParse(sub, out var userId))
        {
            return Unauthorized(new { error = "Token inválido." });
        }

        var usuario = await usuariosDal.GetByIdAsync(userId, cancellationToken);
        if (usuario is null)
        {
            return NotFound();
        }

        return Ok(new UsuarioResponse(usuario.Id, usuario.UsuarioNome, usuario.Email, usuario.DataCriacao));
    }
}

