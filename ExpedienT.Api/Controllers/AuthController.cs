
using ExpedienT.Api.Services;
using ExpedienT.Core.DTOs.Autenticacion;
using ExpedienT.Core.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ExpedienT.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IUsuarioRepository _usuarioRepository;
    private readonly TokenService _tokenService;

    public AuthController(
        IUsuarioRepository usuarioRepository,
        TokenService tokenService)
    {
        _usuarioRepository = usuarioRepository;
        _tokenService = tokenService;
    }

    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginDto dto)
    {
        var usuario = await _usuarioRepository.ObtenerUsuarioPorCorreoAsync(dto.Correo.Trim());

        if (usuario is null || !usuario.Estado)
        {
            return Unauthorized(new
            {
                mensaje = "Correo o contraseña incorrectos."
            });
        }

        var hash = usuario.ContrasenaHash;

        if (string.IsNullOrWhiteSpace(hash) ||
            !hash.StartsWith("$2"))
        {
            return Unauthorized(new
            {
                mensaje = "Correo o contraseña incorrectos."
            });
        }

        var contrasenaValida = BCrypt.Net.BCrypt.Verify(
            dto.Contrasena,
            hash
        );

        if (!contrasenaValida)
        {
            return Unauthorized(new
            {
                mensaje = "Correo o contraseña incorrectos."
            });
        }

        var respuesta = _tokenService.GenerarToken(usuario);

        return Ok(respuesta);
    }
}
