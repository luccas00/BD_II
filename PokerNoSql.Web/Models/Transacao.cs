using MongoDB.Bson.Serialization.Attributes;

namespace PokerNoSql.Web.Models;

[BsonIgnoreExtraElements]
public sealed class Transacao
{
    [BsonId]
    public string Id { get; set; } = Guid.NewGuid().ToString("N");

    public string IdJogador_REF { get; set; } = string.Empty;
    public string Tipo { get; set; } = "resultado_mao";
    public decimal Valor { get; set; }
    public DateTime DataHora { get; set; } = DateTime.UtcNow;
    public string Status { get; set; } = "confirmada";
    public ReferenciaTransacao Referencia { get; set; } = new();
}

public sealed class ReferenciaTransacao
{
    public string? IdMao_REF { get; set; }
    public string Descricao { get; set; } = string.Empty;
}
