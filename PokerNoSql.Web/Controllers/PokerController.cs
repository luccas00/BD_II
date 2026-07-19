using Microsoft.AspNetCore.Mvc;
using PokerNoSql.Web.Data;
using PokerNoSql.Web.Models;
using PokerNoSql.Web.Services;

namespace PokerNoSql.Web.Controllers;

public sealed class PokerController : Controller
{
    private static readonly string[] AcoesValidas = ["check", "call", "raise", "fold", "all-in"];
    private readonly PokerRepository _repository;
    private readonly PokerEngine _engine;

    public PokerController(PokerRepository repository, PokerEngine engine)
    {
        _repository = repository;
        _engine = engine;
    }

    // Modo rápido: gera e persiste uma mão completa em uma única operação.
    public async Task<IActionResult> NovaMao()
    {
        await CarregarOpcoesAsync();
        return View(new NovaMaoRequest());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> NovaMao(NovaMaoRequest request)
    {
        var jogador = await _repository.ObterJogadorAsync(request.IdJogador);
        var mesa = await _repository.ObterMesaAsync(request.IdMesa);

        ValidarConfiguracao(request.IdJogador, request.IdMesa, request.QuantidadeBots, jogador, mesa);

        if (!AcoesValidas.Contains(request.AcaoJogador, StringComparer.OrdinalIgnoreCase))
        {
            ModelState.AddModelError(nameof(request.AcaoJogador), "Selecione uma ação válida.");
        }

        if (!ModelState.IsValid || jogador is null || mesa is null)
        {
            await CarregarOpcoesAsync();
            return View(request);
        }

        try
        {
            var mao = _engine.GerarMaoSimulada(jogador, mesa, request);
            await _repository.SalvarResultadoMaoAsync(mao, jogador.Id);

            TempData["Sucesso"] = "Mão simulada e persistida no MongoDB.";
            return RedirectToAction("Detalhe", "Historico", new { id = mao.Id });
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            await CarregarOpcoesAsync();
            return View(request);
        }
    }

    // Modo interativo: inicia uma mão e salva o documento como em andamento.
    public async Task<IActionResult> Jogar(string? idJogador, string? idMesa, int quantidadeBots = 2)
    {
        await CarregarOpcoesAsync();
        return View(new IniciarPartidaRequest
        {
            IdJogador = idJogador ?? string.Empty,
            IdMesa = idMesa ?? string.Empty,
            QuantidadeBots = Math.Clamp(quantidadeBots, 2, 5)
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Jogar(IniciarPartidaRequest request)
    {
        var jogador = await _repository.ObterJogadorAsync(request.IdJogador);
        var mesa = await _repository.ObterMesaAsync(request.IdMesa);

        ValidarConfiguracao(request.IdJogador, request.IdMesa, request.QuantidadeBots, jogador, mesa);

        if (!ModelState.IsValid || jogador is null || mesa is null)
        {
            await CarregarOpcoesAsync();
            return View(request);
        }

        try
        {
            var mao = _engine.IniciarMaoInterativa(jogador, mesa, request);
            await _repository.CriarMaoEmAndamentoAsync(mao);

            TempData["Sucesso"] = "Mão iniciada. O documento foi salvo com status em andamento.";
            return RedirectToAction(nameof(Partida), new { id = mao.Id });
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            await CarregarOpcoesAsync();
            return View(request);
        }
    }

    public async Task<IActionResult> Partida(string id)
    {
        var mao = await _repository.ObterMaoAsync(id);
        if (mao is null)
        {
            return NotFound();
        }

        if (!mao.EhInterativa)
        {
            return RedirectToAction("Detalhe", "Historico", new { id = mao.Id });
        }

        var mesa = await _repository.ObterMesaAsync(mao.IdMesa_REF);
        var humano = mao.Participantes.FirstOrDefault(x => !x.EhBot && x.IdJogador_REF == mao.IdJogadorHumano_REF);

        if (mesa is null || humano is null)
        {
            return NotFound();
        }

        return View(new PartidaViewModel
        {
            Mao = mao,
            Mesa = mesa,
            Humano = humano
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Acao(AcaoPartidaRequest request)
    {
        if (!AcoesValidas.Contains(request.Acao, StringComparer.OrdinalIgnoreCase))
        {
            TempData["Erro"] = "Selecione uma ação válida.";
            return RedirectToAction(nameof(Partida), new { id = request.IdMao });
        }

        var mao = await _repository.ObterMaoAsync(request.IdMao);
        if (mao is null)
        {
            return NotFound();
        }

        var mesa = await _repository.ObterMesaAsync(mao.IdMesa_REF);
        if (mesa is null)
        {
            return NotFound();
        }

        if (!mao.EmAndamento)
        {
            TempData["Erro"] = "Esta mão já foi finalizada.";
            return RedirectToAction(nameof(Partida), new { id = mao.Id });
        }

        try
        {
            _engine.AplicarAcaoInterativa(mao, mesa, request);

            if (mao.Status == "finalizada")
            {
                await _repository.FinalizarMaoInterativaAsync(
                    mao,
                    mao.IdJogadorHumano_REF ?? string.Empty);
                TempData["Sucesso"] = "Mão finalizada e resultado persistido no MongoDB.";
            }
            else
            {
                await _repository.AtualizarMaoAsync(mao);
                TempData["Sucesso"] = $"Ação registrada. A mão avançou para {mao.RodadaAtual}.";
            }
        }
        catch (InvalidOperationException ex)
        {
            TempData["Erro"] = ex.Message;
        }

        return RedirectToAction(nameof(Partida), new { id = mao.Id });
    }

    private void ValidarConfiguracao(
        string idJogador,
        string idMesa,
        int quantidadeBots,
        Jogador? jogador,
        Mesa? mesa)
    {
        if (string.IsNullOrWhiteSpace(idJogador) || jogador is null)
        {
            ModelState.AddModelError("IdJogador", "Jogador não encontrado.");
        }

        if (string.IsNullOrWhiteSpace(idMesa) || mesa is null)
        {
            ModelState.AddModelError("IdMesa", "Mesa não encontrada.");
        }

        if (jogador is not null && jogador.Saldo <= 0)
        {
            ModelState.AddModelError("IdJogador", "O jogador selecionado está sem saldo.");
        }

        if (mesa is not null && quantidadeBots + 1 > mesa.LimiteJogadores)
        {
            ModelState.AddModelError("QuantidadeBots",
                $"Essa mesa aceita no máximo {mesa.LimiteJogadores - 1} bots além do jogador humano.");
        }
    }

    private async Task CarregarOpcoesAsync()
    {
        ViewBag.Jogadores = await _repository.ListarJogadoresAsync();
        ViewBag.Mesas = (await _repository.ListarMesasAsync())
            .Where(x => x.Status == "ativa")
            .ToList();
    }
}
