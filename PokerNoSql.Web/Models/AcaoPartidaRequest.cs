using System.ComponentModel.DataAnnotations;

namespace PokerNoSql.Web.Models;

public sealed class AcaoPartidaRequest
{
    [Required]
    public string IdMao { get; set; } = string.Empty;

    [Required(ErrorMessage = "Selecione uma ação.")]
    public string Acao { get; set; } = string.Empty;

    [Range(0d, 10000000d, ErrorMessage = "Informe um valor válido para o raise.")]
    public decimal ValorRaise { get; set; }
}
