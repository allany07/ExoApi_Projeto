using System.ComponentModel.DataAnnotations;

namespace ExoApi.Models;

public class Usuario
{
    public int Id { get; set; }

    [Required, EmailAddress, StringLength(255)]
    public string Email { get; set; } = string.Empty;

    // Armazena hash BCrypt, nunca a senha em texto puro.
    [Required, StringLength(100)]
    public string Senha { get; set; } = string.Empty;

    [Required, StringLength(30)]
    public string Perfil { get; set; } = "Usuario";
}
