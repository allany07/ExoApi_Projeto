using System.ComponentModel.DataAnnotations;

namespace ExoApi.DTOs;

public class LoginDto
{
    [Required, EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    public string Senha { get; set; } = string.Empty;
}

public record LoginRespostaDto(string Token, DateTime ExpiraEm, string Email, string Perfil);
