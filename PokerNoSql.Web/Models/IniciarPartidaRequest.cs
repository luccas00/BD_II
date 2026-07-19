using System.ComponentModel.DataAnnotations;

namespace PokerNoSql.Web.Models;

public sealed class IniciarPartidaRequest
{
    [Required(ErrorMessage = "Selecione o jogador.")]
    public string IdJogador { get; set; } = string.Empty;

    [Required(ErrorMessage = "Selecione a mesa.")]
    public string IdMesa { get; set; } = string.Empty;

    [Range(2, 5, ErrorMessage = "Escolha entre 2 e 5 bots.")]
    public int QuantidadeBots { get; set; } = 2;
}
