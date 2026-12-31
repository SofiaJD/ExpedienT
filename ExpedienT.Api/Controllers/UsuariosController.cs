using ExpedienT.Api.Services;
using ExpedienT.Core.DTOs.Usuarios;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ExpedienT.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class UsuariosController : ControllerBase
{
    private readonly UsuarioService _usuarioService;

    public UsuariosController(UsuarioService usuarioService)
    {
        _usuarioService = usuarioService;
    }

    [HttpGet]
    public async Task<IActionResult> ObtenerUsuarios()
    {
        var usuarios = await _usuarioService.ObtenerUsuariosAsync();

        return Ok(usuarios);
    }

    [HttpGet("{idUsuario:int}")]
    public async Task<IActionResult> ObtenerUsuarioPorId(int idUsuario)
    {
        if (idUsuario <= 0)
            return BadRequest("El identificador del usuario no es válido.");

        var usuario = await _usuarioService.ObtenerUsuarioPorIdAsync(idUsuario);

        if (usuario is null)
            return NotFound("El usuario solicitado no existe.");

        return Ok(usuario);
    }

    [HttpPost]
    public async Task<IActionResult> CrearUsuario(
        [FromBody] CrearUsuarioDto datos)
    {
        try
        {
            var idUsuario = await _usuarioService.CrearUsuarioAsync(datos);

            var usuario = await _usuarioService.ObtenerUsuarioPorIdAsync(idUsuario);

            return CreatedAtAction(
                nameof(ObtenerUsuarioPorId),
                new { idUsuario },
                usuario
            );
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(ex.Message);
        }
    }

    [HttpPut("{idUsuario:int}")]
    public async Task<IActionResult> ActualizarUsuario(
        int idUsuario,
        [FromBody] ActualizarUsuarioDto datos)
    {
        if (idUsuario <= 0)
            return BadRequest("El identificador del usuario no es válido.");

        try
        {
            var actualizado = await _usuarioService.ActualizarUsuarioAsync(idUsuario, datos);

            if (!actualizado)
                return NotFound("El usuario solicitado no existe.");

            return NoContent();
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(ex.Message);
        }
    }
}
