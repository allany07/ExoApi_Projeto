using System.ComponentModel.DataAnnotations;

namespace ExoApi.DTOs;

public class CriarProjetoDto
{
    [Required, StringLength(150, MinimumLength = 2)]
    public string Nome { get; set; } = string.Empty;

    [StringLength(1000)]
    public string? Descricao { get; set; }

    [Required, RegularExpression("^(Planejado|Em andamento|Concluído|Cancelado)$",
        ErrorMessage = "Status deve ser Planejado, Em andamento, Concluído ou Cancelado.")]
    public string Status { get; set; } = "Planejado";

    public DateTime? DataInicio { get; set; }
    public DateTime? DataFim { get; set; }
}

public class AtualizarProjetoDto : CriarProjetoDto { }
