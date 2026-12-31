using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using ExpedienT.Api.Configuration;
using ExpedienT.Core.DTOs.Autenticacion;
using ExpedienT.Core.Entities;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace ExpedienT.Api.Services;

public class TokenService
{
    private readonly JwtSettings _settings;

    public TokenService(IOptions<JwtSettings> options)
    {
        _settings = options.Value;
    }

    public LoginResponseDto GenerarToken(Usuario usuario, string? nombreRol = null)
    {
        var minutosExpiracion = _settings.ExpirationMinutes > 0
            ? _settings.ExpirationMinutes
            : 60;

        var ahora = DateTime.UtcNow;
        var fechaExpiracion = ahora.AddMinutes(minutosExpiracion);

        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, usuario.IdUsuario.ToString()),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new(ClaimTypes.NameIdentifier, usuario.IdUsuario.ToString()),
            new(ClaimTypes.Name, usuario.Nombre),
            new(ClaimTypes.Email, usuario.Correo),
            new("IdRol", usuario.IdRol.ToString()),
            new("IdInstitucion", usuario.IdInstitucion.ToString())
        };

        if (!string.IsNullOrWhiteSpace(nombreRol))
        {
            claims.Add(new Claim(ClaimTypes.Role, nombreRol.Trim()));
        }

        claims.Add(new Claim(ClaimTypes.Role, usuario.IdRol.ToString()));

        var clave = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(_settings.SecretKey)
        );

        var credenciales = new SigningCredentials(
            clave,
            SecurityAlgorithms.HmacSha256
        );

        var token = new JwtSecurityToken(
            issuer: _settings.Issuer,
            audience: _settings.Audience,
            claims: claims,
            notBefore: ahora,
            expires: fechaExpiracion,
            signingCredentials: credenciales
        );

        return new LoginResponseDto
        {
            Token = new JwtSecurityTokenHandler().WriteToken(token),
            FechaExpiracion = fechaExpiracion,
            IdUsuario = usuario.IdUsuario,
            Nombre = usuario.Nombre,
            Correo = usuario.Correo,
            IdRol = usuario.IdRol,
            IdInstitucion = usuario.IdInstitucion
        };
    }
}
