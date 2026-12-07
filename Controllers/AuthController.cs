using ExoApi.Data;
using ExoApi.DTOs;
using ExoApi.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ExoApi.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController(ExoApiContext context, ITokenService tokenService) : ControllerBase
{
    /// <summary>Autentica um usuário e retorna um token JWT.</summary>
    [HttpPost("login")]
    [ProducesResponseType(typeof(LoginRespostaDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Login(LoginDto dto)
    {
        var usuario = await context.Usuarios
            .FirstOrDefaultAsync(u => u.Email == dto.Email);

        if (usuario is null || !BCrypt.Net.BCrypt.Verify(dto.Senha, usuario.Senha))
            return Unauthorized(new { mensagem = "E-mail ou senha inválidos." });

        var (token, expiraEm) = tokenService.GerarToken(usuario);
        return Ok(new LoginRespostaDto(token, expiraEm, usuario.Email, usuario.Perfil));
    }
}
