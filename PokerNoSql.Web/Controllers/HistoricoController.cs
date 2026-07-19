using Microsoft.AspNetCore.Mvc;
using PokerNoSql.Web.Data;
using PokerNoSql.Web.Models;

namespace PokerNoSql.Web.Controllers;

public sealed class HistoricoController : Controller
{
    private readonly PokerRepository _repository;

    public HistoricoController(PokerRepository repository)
    {
        _repository = repository;
    }

    public async Task<IActionResult> Index(string? idJogador)
    {
        var viewModel = new HistoricoViewModel
        {
            IdJogador = idJogador,
            Jogadores = await _repository.ListarJogadoresAsync(),
            Maos = string.IsNullOrWhiteSpace(idJogador)
                ? await _repository.ListarMaosAsync()
                : await _repository.ListarMaosPorJogadorAsync(idJogador)
        };

        return View(viewModel);
    }

    public async Task<IActionResult> Detalhe(string id)
    {
        var mao = await _repository.ObterMaoAsync(id);
        return mao is null ? NotFound() : View(mao);
    }
}
