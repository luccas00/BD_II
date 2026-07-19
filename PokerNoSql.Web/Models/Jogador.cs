using System.ComponentModel.DataAnnotations;
using MongoDB.Bson.Serialization.Attributes;

namespace PokerNoSql.Web.Models;

[BsonIgnoreExtraElements]
public sealed class Jogador
{
    [BsonId]
    public string Id { get; set; } = Guid.NewGuid().ToString("N");

    [Required(ErrorMessage = "Informe o nome do jogador.")]
    [StringLength(80, MinimumLength = 2, ErrorMessage = "O nome deve ter entre 2 e 80 caracteres.")]
    public string Nome { get; set; } = string.Empty;

    [Required(ErrorMessage = "Informe o país.")]
    [StringLength(60)]
    public string Pais { get; set; } = "Brasil";

    [Range(0d, 10000000d, ErrorMessage = "O saldo deve ser maior ou igual a zero.")]
    public decimal Saldo { get; set; } = 1000;

    [Required]
    public string Nivel { get; set; } = "iniciante";

    public DateTime DataCadastro { get; set; } = DateTime.UtcNow;

    public EstatisticasJogador Estatisticas { get; set; } = new();

    [BsonIgnore]
    public decimal TaxaVitoria => Estatisticas.TotalMaosJogadas == 0
        ? 0
        : Math.Round((decimal)Estatisticas.TotalVitorias / Estatisticas.TotalMaosJogadas * 100, 1);
}

public sealed class EstatisticasJogador
{
    public int TotalMaosJogadas { get; set; }
    public int TotalVitorias { get; set; }
    public decimal MaiorPoteVencido { get; set; }
    public decimal TotalGanhos { get; set; }
    public decimal TotalPerdas { get; set; }
}
