namespace PokerNoSql.Web.Models;

public sealed class HistoricoViewModel
{
    public string? IdJogador { get; set; }
    public List<Jogador> Jogadores { get; set; } = new();
    public List<Mao> Maos { get; set; } = new();
}
