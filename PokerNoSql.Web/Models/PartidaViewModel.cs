namespace PokerNoSql.Web.Models;

public sealed class PartidaViewModel
{
    public required Mao Mao { get; init; }
    public required Mesa Mesa { get; init; }
    public required ParticipanteMao Humano { get; init; }

    public decimal ValorParaPagar => Math.Max(0, Mao.MaiorApostaAtual - Humano.ApostaRodada);
    public bool PodeDarCheck => ValorParaPagar == 0;
    public bool PodeAgir => Mao.EmAndamento && !Humano.Desistiu && !Humano.EstaAllIn;
    public decimal RaiseMinimo => Mao.MaiorApostaAtual + Mesa.BigBlind;
    public decimal RaiseMaximo => Humano.ApostaRodada + Humano.StackAtual;
    public int QuantidadeBots => Mao.Participantes.Count(x => x.EhBot);
}
