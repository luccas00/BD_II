using MongoDB.Bson.Serialization.Attributes;

namespace PokerNoSql.Web.Models;

[BsonIgnoreExtraElements]
public sealed class Mao
{
    [BsonId]
    public string Id { get; set; } = Guid.NewGuid().ToString("N");

    public string Modo { get; set; } = "simulada";
    public string IdMesa_REF { get; set; } = string.Empty;
    public string NomeMesa { get; set; } = string.Empty;
    public string? IdJogadorHumano_REF { get; set; }
    public DateTime DataHoraInicio { get; set; } = DateTime.UtcNow;
    public DateTime? DataHoraFim { get; set; }
    public decimal PoteAtual { get; set; }
    public decimal PoteFinal { get; set; }
    public decimal MaiorApostaAtual { get; set; }
    public string RodadaAtual { get; set; } = "pre-flop";
    public string Status { get; set; } = "finalizada";
    public string? Vencedor_REF { get; set; }
    public string? NomeVencedor { get; set; }
    public string ClassificacaoVencedora { get; set; } = string.Empty;
    public string ResultadoDescricao { get; set; } = string.Empty;

    public List<Carta> BaralhoRestante { get; set; } = new();
    public List<Carta> CartasComunitarias { get; set; } = new();
    public List<ParticipanteMao> Participantes { get; set; } = new();
    public List<AcaoPoker> Acoes { get; set; } = new();

    [BsonIgnore]
    public bool EmAndamento => Status.Equals("em_andamento", StringComparison.OrdinalIgnoreCase);

    [BsonIgnore]
    public bool EhInterativa => Modo.Equals("interativa", StringComparison.OrdinalIgnoreCase);
}

public sealed class ParticipanteMao
{
    public string IdJogador_REF { get; set; } = string.Empty;
    public string Nome { get; set; } = string.Empty;
    public bool EhBot { get; set; }
    public int Posicao { get; set; }
    public decimal StackInicial { get; set; }
    public decimal StackAtual { get; set; }
    public decimal StackFinal { get; set; }
    public decimal ApostaRodada { get; set; }
    public decimal ValorApostado { get; set; }
    public string Resultado { get; set; } = string.Empty;
    public decimal ValorGanho { get; set; }
    public bool Desistiu { get; set; }
    public bool EstaAllIn { get; set; }
    public List<Carta> CartasPrivadas { get; set; } = new();
    public long PontuacaoFinal { get; set; }
    public string Classificacao { get; set; } = string.Empty;

    [BsonIgnore]
    public decimal ResultadoLiquido => StackFinal - StackInicial;
}

public sealed class AcaoPoker
{
    public string IdJogador_REF { get; set; } = string.Empty;
    public string Nome { get; set; } = string.Empty;
    public string TipoAcao { get; set; } = string.Empty;
    public string Rodada { get; set; } = string.Empty;
    public decimal Valor { get; set; }
    public int Ordem { get; set; }
    public DateTime DataHora { get; set; } = DateTime.UtcNow;
}
