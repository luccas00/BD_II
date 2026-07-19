using Microsoft.AspNetCore.Mvc;
using PokerNoSql.Web.Data;
using PokerNoSql.Web.Models;

namespace PokerNoSql.Web.Controllers;

public sealed class JogadoresController : Controller
{
    private static readonly string[] NiveisValidos = ["iniciante", "intermediario", "avancado"];
    private readonly PokerRepository _repository;

    public JogadoresController(PokerRepository repository)
    {
        _repository = repository;
    }

    public async Task<IActionResult> Index() => View(await _repository.ListarJogadoresAsync());

    public async Task<IActionResult> Detalhes(string id)
    {
        var jogador = await _repository.ObterJogadorAsync(id);
        return jogador is null ? NotFound() : View(jogador);
    }

    public IActionResult Criar() => View(new Jogador());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Criar(Jogador jogador)
    {
        ValidarNivel(jogador.Nivel);

        if (!ModelState.IsValid)
        {
            return View(jogador);
        }

        jogador.Id = Guid.NewGuid().ToString("N");
        jogador.DataCadastro = DateTime.UtcNow;
        jogador.Estatisticas = new EstatisticasJogador();

        await _repository.CriarJogadorAsync(jogador);
        TempData["Sucesso"] = "Jogador cadastrado com sucesso.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Editar(string id)
    {
        var jogador = await _repository.ObterJogadorAsync(id);
        return jogador is null ? NotFound() : View(jogador);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Editar(string id, Jogador formulario)
    {
        var jogador = await _repository.ObterJogadorAsync(id);
        if (jogador is null)
        {
            return NotFound();
        }

        ValidarNivel(formulario.Nivel);
        if (!ModelState.IsValid)
        {
            formulario.Id = id;
            formulario.DataCadastro = jogador.DataCadastro;
            formulario.Estatisticas = jogador.Estatisticas;
            return View(formulario);
        }

        jogador.Nome = formulario.Nome.Trim();
        jogador.Pais = formulario.Pais.Trim();
        jogador.Nivel = formulario.Nivel;
        jogador.Saldo = formulario.Saldo;

        await _repository.AtualizarJogadorAsync(jogador);
        TempData["Sucesso"] = "Jogador atualizado com sucesso.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Excluir(string id)
    {
        var jogador = await _repository.ObterJogadorAsync(id);
        return jogador is null ? NotFound() : View(jogador);
    }

    [HttpPost, ActionName("Excluir")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ConfirmarExclusao(string id)
    {
        await _repository.ExcluirJogadorAsync(id);
        TempData["Sucesso"] = "Jogador excluído. O histórico das mãos foi preservado.";
        return RedirectToAction(nameof(Index));
    }

    private void ValidarNivel(string nivel)
    {
        if (!NiveisValidos.Contains(nivel, StringComparer.OrdinalIgnoreCase))
        {
            ModelState.AddModelError(nameof(Jogador.Nivel), "Selecione um nível válido.");
        }
    }
}
