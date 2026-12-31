using System.Security.Claims;
using ExpedienT.Api.Services;
using ExpedienT.Core.DTOs.Autenticacion;
using ExpedienT.Core.Entities;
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
    private readonly IHistorialRepository? _historialRepository;
    private readonly IRolRepository? _rolRepository;
    private readonly ILogger<AuthController> _logger;

    public AuthController(
        IUsuarioRepository usuarioRepository,
        TokenService tokenService,
        ILogger<AuthController> logger,
        IHistorialRepository? historialRepository = null,
        IRolRepository? rolRepository = null)
    {
        _usuarioRepository = usuarioRepository;
        _tokenService = tokenService;
        _logger = logger;
        _historialRepository = historialRepository;
        _rolRepository = rolRepository;
    }

    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginDto? dto)
    {
        if (dto is null ||
            string.IsNullOrWhiteSpace(dto.Correo) ||
            string.IsNullOrWhiteSpace(dto.Contrasena))
        {
            return BadRequest(new
            {
                mensaje = "Debe proporcionar correo y contraseña."
            });
        }

        var correoNormalizado = dto.Correo.Trim().ToLowerInvariant();
        var usuario = await _usuarioRepository.ObtenerUsuarioPorCorreoAsync(correoNormalizado);

        if (usuario is null || !usuario.Estado)
        {
            _logger.LogWarning("Intento de login fallido para correo {Correo}.", correoNormalizado);
            return Unauthorized(new
            {
                mensaje = "Correo o contraseña incorrectos."
            });
        }

        var hash = usuario.ContrasenaHash;
        if (string.IsNullOrWhiteSpace(hash) || !hash.StartsWith("$2"))
        {
            _logger.LogWarning("Hash inválido para usuario {IdUsuario}.", usuario.IdUsuario);
            return Unauthorized(new
            {
                mensaje = "Correo o contraseña incorrectos."
            });
        }

        var contrasenaValida = BCrypt.Net.BCrypt.Verify(dto.Contrasena, hash);
        if (!contrasenaValida)
        {
            _logger.LogWarning("Contraseña incorrecta para usuario {IdUsuario}.", usuario.IdUsuario);
            return Unauthorized(new
            {
                mensaje = "Correo o contraseña incorrectos."
            });
        }

        string? nombreRol = null;
        if (_rolRepository is not null)
        {
            var rol = await _rolRepository.ObtenerRolPorIdAsync(usuario.IdRol);
            nombreRol = rol?.NombreRol;
        }

        var respuesta = _tokenService.GenerarToken(usuario, nombreRol);

        if (_historialRepository is not null)
        {
            await _historialRepository.RegistrarHistorialAsync(new Historial
            {
                IdUsuario = usuario.IdUsuario,
                Accion = "Login",
                Detalle = $"Inicio de sesión exitoso desde {HttpContext.Connection.RemoteIpAddress}",
                Fecha = DateTime.UtcNow
            });
        }

        return Ok(respuesta);
    }

    [Authorize]
    [HttpGet("perfil")]
    public IActionResult Perfil()
    {
        var idUsuario = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var nombre = User.FindFirstValue(ClaimTypes.Name);
        var correo = User.FindFirstValue(ClaimTypes.Email);
        var roles = User.FindAll(ClaimTypes.Role).Select(c => c.Value).ToArray();
        var idInstitucion = User.FindFirstValue("IdInstitucion");

        return Ok(new
        {
            idUsuario,
            nombre,
            correo,
            roles,
            idInstitucion
        });
    }
}
