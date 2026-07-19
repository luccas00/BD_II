using MongoDB.Bson.Serialization.Attributes;

namespace PokerNoSql.Web.Models;

public sealed class Carta
{
    public string Valor { get; set; } = string.Empty;
    public string Naipe { get; set; } = string.Empty;
    public int Forca { get; set; }

    [BsonIgnore]
    public string SimboloNaipe => Naipe.ToLowerInvariant() switch
    {
        "copas" => "♥",
        "ouros" => "♦",
        "espadas" => "♠",
        "paus" => "♣",
        _ => "?"
    };

    [BsonIgnore]
    public bool EhVermelha =>
        Naipe.Equals("Copas", StringComparison.OrdinalIgnoreCase) ||
        Naipe.Equals("Ouros", StringComparison.OrdinalIgnoreCase);

    public override string ToString() => $"{Valor}{SimboloNaipe}";
}
