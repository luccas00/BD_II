using System.ComponentModel.DataAnnotations;
using MongoDB.Bson.Serialization.Attributes;

namespace PokerNoSql.Web.Models;

[BsonIgnoreExtraElements]
public sealed class Mesa
{
    [BsonId]
    public string Id { get; set; } = Guid.NewGuid().ToString("N");

    [Required(ErrorMessage = "Informe o nome da mesa.")]
    [StringLength(60, MinimumLength = 2)]
    public string Nome { get; set; } = "Mesa Principal";

    [Required]
    public string Tipo { get; set; } = "cash";

    [Required]
    public string Status { get; set; } = "ativa";

    [Range(0.01d, 1000000d, ErrorMessage = "Informe um small blind válido.")]
    public decimal SmallBlind { get; set; } = 5;

    [Range(0.01d, 1000000d, ErrorMessage = "Informe um big blind válido.")]
    public decimal BigBlind { get; set; } = 10;

    [Range(3, 6, ErrorMessage = "A mesa deve aceitar entre 3 e 6 jogadores.")]
    public int LimiteJogadores { get; set; } = 4;

    public DateTime DataCriacao { get; set; } = DateTime.UtcNow;

    public List<JogadorSentado> JogadoresSentados { get; set; } = new();
}

public sealed class JogadorSentado
{
    public string IdJogador_REF { get; set; } = string.Empty;
    public string Nome { get; set; } = string.Empty;
    public int Posicao { get; set; }
    public decimal StackAtual { get; set; }
}
