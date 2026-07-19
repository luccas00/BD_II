namespace PokerNoSql.Web.Models;

public sealed class DashboardViewModel
{
    public long TotalJogadores { get; set; }
    public long TotalMesas { get; set; }
    public long TotalMaos { get; set; }
    public decimal MaiorPote { get; set; }
    public decimal TotalFichas { get; set; }
    public List<Mao> UltimasMaos { get; set; } = new();
    public List<Jogador> Ranking { get; set; } = new();
}
