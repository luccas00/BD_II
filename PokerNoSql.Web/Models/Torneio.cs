using MongoDB.Bson.Serialization.Attributes;

namespace PokerNoSql.Web.Models;

public sealed class Torneio
{
    [BsonId]
    public string Id { get; set; } = Guid.NewGuid().ToString("N");

    public string Nome { get; set; } = string.Empty;
    public decimal BuyIn { get; set; }
    public decimal PremiacaoTotal { get; set; }
    public string Status { get; set; } = "planejado";
    public DateTime DataInicio { get; set; } = DateTime.UtcNow;
    public DateTime? DataFim { get; set; }

    public List<MesaResumo> Mesas { get; set; } = new();
}

public sealed class MesaResumo
{
    public string IdMesa_REF { get; set; } = string.Empty;
    public string Tipo { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
}
