using System.ComponentModel.DataAnnotations;

namespace ExoApi.Models;

public class Projeto
{
    public int Id { get; set; }

    [Required, StringLength(150)]
    public string Nome { get; set; } = string.Empty;

    [StringLength(1000)]
    public string? Descricao { get; set; }

    [Required, StringLength(40)]
    public string Status { get; set; } = "Planejado";

    public DateTime DataCriacao { get; set; } = DateTime.UtcNow;

    public DateTime? DataInicio { get; set; }

    public DateTime? DataFim { get; set; }
}
